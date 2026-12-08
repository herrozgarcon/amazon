import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { CreateProductRequest, Product, UpdateProductRequest } from '../models/product.model';
import { ProductService } from '../services/product';
import { CategoryService } from '../../categories/services/category.service';
import { Category } from '../../categories/models/category.model';

@Component({
  selector: 'app-product-management',
  standalone: true,
  imports: [CurrencyPipe, ReactiveFormsModule],
  templateUrl: './product-management.html',
  styleUrl: './product-management.css'
})
export class ProductManagement implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly fb = inject(FormBuilder);

  readonly products = signal<Product[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly showForm = signal(false);
  readonly editingProduct = signal<Product | null>(null);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly categoryError = signal('');
  readonly searchTerm = signal('');
  readonly selectedCategory = signal('all');
  readonly filteredProducts = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const categoryId = this.selectedCategory();
    return this.products().filter(product =>
      (!term || product.name.toLowerCase().includes(term)) &&
      (categoryId === 'all' || product.categoryId === Number(categoryId))
    );
  });

  readonly productForm = this.fb.nonNullable.group({
    categoryId: [0, [Validators.required, Validators.min(1)]],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    description: [''],
    price: [0, [Validators.required, Validators.min(0)]],
    stockQuantity: [0, [Validators.required, Validators.min(0)]],
    imageUrl: ['']
  });

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');
    this.productService.getAllProducts().pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: products => this.products.set(products),
      error: error => this.errorMessage.set(this.apiError(error, 'Failed to load products.'))
    });
  }

  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: categories => { this.categories.set(categories); this.categoryError.set(''); },
      error: error => this.categoryError.set(this.apiError(error, 'Failed to load categories.'))
    });
  }

  openCreateForm(): void {
    this.editingProduct.set(null);
    this.productForm.reset({ categoryId: 0, name: '', description: '', price: 0, stockQuantity: 0, imageUrl: '' });
    this.errorMessage.set('');
    this.showForm.set(true);
  }

  openEditForm(product: Product): void {
    this.editingProduct.set(product);
    this.productForm.reset({ categoryId: product.categoryId, name: product.name, description: product.description ?? '', price: product.price, stockQuantity: product.stockQuantity, imageUrl: product.imageUrl ?? '' });
    this.errorMessage.set('');
    this.showForm.set(true);
  }

  closeForm(): void { this.showForm.set(false); this.editingProduct.set(null); }

  saveProduct(): void {
    if (this.productForm.invalid) { this.productForm.markAllAsTouched(); return; }
    const values = this.productForm.getRawValue();
    const request: CreateProductRequest = {
      categoryId: Number(values.categoryId), name: values.name.trim(), description: values.description.trim() || null,
      price: Number(values.price), stockQuantity: Number(values.stockQuantity), imageUrl: values.imageUrl.trim() || null
    };
    const product = this.editingProduct();
    this.isSaving.set(true);
    this.errorMessage.set('');
    const operation = product
      ? this.productService.updateProduct(product.productId, request as UpdateProductRequest)
      : this.productService.createProduct(request);
    operation.pipe(finalize(() => this.isSaving.set(false))).subscribe({
      next: () => {
        this.successMessage.set(product ? 'Product updated successfully.' : 'Product created successfully.');
        this.closeForm();
        this.loadProducts();
      },
      error: error => this.errorMessage.set(this.apiError(error, product ? 'Failed to update product.' : 'Failed to create product.'))
    });
  }

  deleteProduct(product: Product): void {
    if (!window.confirm(`Are you sure you want to delete “${product.name}”?`)) return;
    this.errorMessage.set('');
    this.successMessage.set('');
    this.productService.deleteProduct(product.productId).subscribe({
      next: () => { this.successMessage.set('Product deleted successfully.'); this.loadProducts(); },
      error: error => this.errorMessage.set(this.apiError(error, 'Failed to delete product.'))
    });
  }

  categoryName(categoryId: number): string {
    return this.categories().find(category => category.categoryId === categoryId)?.name ?? `Category ${categoryId}`;
  }

  stockLabel(quantity: number): string {
    return quantity === 0 ? 'Out of stock' : quantity <= 5 ? 'Low stock' : 'In stock';
  }

  private apiError(error: { status?: number; error?: { message?: string } }, fallback: string): string {
    if (error.status === 0) return 'Unable to connect to the server. Check that the API is running and try again.';
    if (error.status === 401 || error.status === 403) return 'Your session cannot access this action. Please sign in again.';
    return error.error?.message || fallback;
  }
}
