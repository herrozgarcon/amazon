
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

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

  categories = signal<Category[]>([]);
  isLoading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');
  editingCategory = signal<Category | null>(null);

  showForm = signal(false);
  isSaving = signal(false);

  categoryForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['']
  });

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.categoryService.getAllCategories().subscribe({
      next: (response) => {
        this.categories.set(response);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error(error);
        this.errorMessage.set('Unable to load categories.');
        this.isLoading.set(false);
      }
    });
  }
  openCreateForm(): void {
    this.editingCategory.set(null);

    this.categoryForm.reset({
      name: '',
      description: ''
    });

    this.errorMessage.set('');
    this.successMessage.set('');
    this.showForm.set(true);
  }

  openEditForm(category: Category): void {
    this.editingCategory.set(category);

    this.categoryForm.reset({
      name: category.name,
      description: category.description ?? ''
    });

    this.errorMessage.set('');
    this.successMessage.set('');
    this.showForm.set(true);
  }

  updateCategory(): void {
    const category = this.editingCategory();

    if (!category || this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');

    const request = {
      name: this.categoryForm.controls.name.value.trim(),
      description:
        this.categoryForm.controls.description.value.trim() || null
    };

    this.categoryService.updateCategory(
      category.categoryId,
      request
    ).subscribe({
      next: () => {
        this.successMessage.set('Category updated successfully.');
        this.isSaving.set(false);
        this.closeForm();
        this.loadCategories();
      },
      error: (error) => {
        console.error(error);
        this.errorMessage.set('Failed to update category.');
        this.isSaving.set(false);
      }
    });
  }

  saveCategory(): void {
    if (this.editingCategory()) {
      this.updateCategory();
    } else {
      this.createCategory();
    }
  }

  closeForm(): void {
    this.showForm.set(false);
    this.categoryForm.reset();
  }

  createCategory(): void {
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');

    const request = {
      name: this.categoryForm.controls.name.value.trim(),
      description:
        this.categoryForm.controls.description.value.trim() || null
    };

    this.categoryService.createCategory(request).subscribe({
      next: () => {
        this.successMessage.set('Category created successfully.');
        this.isSaving.set(false);
        this.closeForm();
        this.loadCategories();
      },
      error: (error) => {
        console.error(error);
        this.errorMessage.set('Failed to create category.');
        this.isSaving.set(false);
      }
    });
  }


  deleteCategory(category: Category): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete "${category.name}"?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage.set('');
    this.successMessage.set('');

    this.categoryService.deleteCategory(category.categoryId).subscribe({
      next: () => {
        this.successMessage.set('Category deleted successfully.');
        this.loadCategories();
      },
      error: (error) => {
        console.error('Error deleting category:', error);

        if (error.status === 409) {
          this.errorMessage.set(
            'Cannot delete this category because products are associated with it.'
          );
        } else if (error.status === 404) {
          this.errorMessage.set('Category not found.');
          this.loadCategories();
        } else {
          this.errorMessage.set('Failed to delete category.');
        }
      }
    });
  }


}
