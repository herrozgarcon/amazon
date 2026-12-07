import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';

import {CreateProductRequest, Product, UpdateProductRequest} from '../models/product.model';
import { ProductService } from '../services/product';
import {FormBuilder, ReactiveFormsModule, Validators} from '@angular/forms';
import {CategoryService} from '../../categories/services/category.service';
import {Category} from '../../categories/models/category.model';

@Component({
  selector: 'app-product-management',
  standalone: true,
  imports: [CurrencyPipe, ReactiveFormsModule],
  templateUrl: './product-management.html',
  styleUrl: './product-management.css'
})
export class ProductManagement implements OnInit {

  private readonly productService = inject(ProductService);
  private readonly fb = inject(FormBuilder);
  private readonly categoryService = inject(CategoryService);

  categories = signal<Category[]>([]);
  showForm = signal(false);
  isSaving = signal(false);

  products = signal<Product[]>([]);
  isLoading = signal(false);
  errorMessage = signal('');

  editingProduct = signal<Product | null>(null);


  productForm = this.fb.group({
    categoryId: [0, Validators.required],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    description: [''],
    price: [0, [Validators.required, Validators.min(0)]],
    stockQuantity: [0, [Validators.required, Validators.min(0)]],
    imageUrl: ['']
  });

  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: (response) => {
        this.categories.set(response);
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.errorMessage.set('Failed to load categories.');
      }
    });
  }

  openEditForm(product: Product): void {
    this.editingProduct.set(product);

    this.productForm.patchValue({
      categoryId: product.categoryId,
      name: product.name,
      description: product.description ?? '',
      price: product.price,
      stockQuantity: product.stockQuantity,
      imageUrl: product.imageUrl ?? ''
    });

    this.showForm.set(true);
  }


  updateProduct(): void {
    const product = this.editingProduct();

    if (!product || this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const formValue = this.productForm.getRawValue();

    const request: UpdateProductRequest = {
      categoryId: Number(formValue.categoryId),
      name: formValue.name ?? '',
      description: formValue.description || null,
      price: Number(formValue.price),
      stockQuantity: Number(formValue.stockQuantity),
      imageUrl: formValue.imageUrl || null
    };

    this.isSaving.set(true);
    this.errorMessage.set('');

    this.productService.updateProduct(product.productId, request).subscribe({
      next: () => {
        this.showForm.set(false);
        this.editingProduct.set(null);
        this.isSaving.set(false);
        this.loadProducts();
      },
      error: (error) => {
        console.error('Error updating product:', error);
        this.errorMessage.set(
          error.error?.message || 'Failed to update product.'
        );
        this.isSaving.set(false);
      }
    });
  }

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  openCreateForm(): void {
    this.editingProduct.set(null);

    this.productForm.reset({
      categoryId: 0,
      name: '',
      description: '',
      price: 0,
      stockQuantity: 0,
      imageUrl: ''
    });

    this.showForm.set(true);
  }

  createProduct(): void {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const formValue = this.productForm.getRawValue();

    const request: CreateProductRequest = {
      categoryId: Number(formValue.categoryId),
      name: formValue.name ?? '',
      description: formValue.description || null,
      price: Number(formValue.price),
      stockQuantity: Number(formValue.stockQuantity),
      imageUrl: formValue.imageUrl || null
    };

    this.isSaving.set(true);
    this.errorMessage.set('');

    this.productService.createProduct(request).subscribe({
      next: () => {
        this.showForm.set(false);
        this.isSaving.set(false);
        this.productForm.reset();

        this.loadProducts();
      },
      error: (error) => {
        console.error('Error creating product:', error);

        this.errorMessage.set(
          error.error?.message || 'Failed to create product.'
        );

        this.isSaving.set(false);
      }
    });
  }

  loadProducts(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.productService.getAllProducts().subscribe({
      next: (response) => {
        this.products.set(response);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.errorMessage.set('Failed to load products.');
        this.isLoading.set(false);
      }
    });
  }

  deleteProduct(product: Product): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete "${product.name}"?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage.set('');

    this.productService.deleteProduct(product.productId).subscribe({
      next: () => {
        this.loadProducts();
      },
      error: (error) => {
        console.error('Error deleting product:', error);

        this.errorMessage.set(
          error.error?.message || 'Failed to delete product.'
        );
      }
    });
  }
}
