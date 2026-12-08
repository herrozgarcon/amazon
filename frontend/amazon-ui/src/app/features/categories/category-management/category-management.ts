import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { CategoryService } from '../services/category.service';
import { Category } from '../models/category.model';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagement implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly fb = inject(FormBuilder);

  readonly categories = signal<Category[]>([]);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly showForm = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly editingCategory = signal<Category | null>(null);
  readonly searchTerm = signal('');
  readonly filteredCategories = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    return this.categories().filter(category => !term || category.name.toLowerCase().includes(term));
  });
  readonly categoryForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['']
  });

  ngOnInit(): void { this.loadCategories(); }

  loadCategories(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');
    this.categoryService.getAllCategories().pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: response => this.categories.set(response),
      error: error => this.errorMessage.set(error.status === 0 ? 'Unable to connect to the server. Check that the API is running.' : error.status === 401 || error.status === 403 ? 'Your session cannot access categories. Please sign in again.' : 'Unable to load categories.')
    });
  }

  openCreateForm(): void {
    this.editingCategory.set(null);
    this.categoryForm.reset({ name: '', description: '' });
    this.errorMessage.set('');
    this.showForm.set(true);
  }

  openEditForm(category: Category): void {
    this.editingCategory.set(category);
    this.categoryForm.reset({ name: category.name, description: category.description ?? '' });
    this.errorMessage.set('');
    this.showForm.set(true);
  }

  closeForm(): void { this.showForm.set(false); this.editingCategory.set(null); }

  saveCategory(): void {
    if (this.categoryForm.invalid) { this.categoryForm.markAllAsTouched(); return; }
    const category = this.editingCategory();
    const values = this.categoryForm.getRawValue();
    const request = { name: values.name.trim(), description: values.description.trim() || null };
    this.isSaving.set(true);
    this.errorMessage.set('');
    const operation = category
      ? this.categoryService.updateCategory(category.categoryId, request)
      : this.categoryService.createCategory(request);
    operation.pipe(finalize(() => this.isSaving.set(false))).subscribe({
      next: () => {
        this.successMessage.set(category ? 'Category updated successfully.' : 'Category created successfully.');
        this.closeForm();
        this.loadCategories();
      },
      error: error => this.errorMessage.set(error.status === 0 ? 'Unable to connect to the server.' : error.error?.message || (category ? 'Failed to update category.' : 'Failed to create category.'))
    });
  }

  deleteCategory(category: Category): void {
    if (!window.confirm(`Are you sure you want to delete “${category.name}”?`)) return;
    this.errorMessage.set('');
    this.successMessage.set('');
    this.categoryService.deleteCategory(category.categoryId).subscribe({
      next: () => { this.successMessage.set('Category deleted successfully.'); this.loadCategories(); },
      error: error => {
        if (error.status === 409) this.errorMessage.set('Cannot delete this category because products are associated with it.');
        else if (error.status === 404) { this.errorMessage.set('Category not found.'); this.loadCategories(); }
        else this.errorMessage.set(error.status === 0 ? 'Unable to connect to the server.' : error.error?.message || 'Failed to delete category.');
      }
    });
  }
}
