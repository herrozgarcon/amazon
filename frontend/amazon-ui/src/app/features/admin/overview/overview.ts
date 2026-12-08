import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { Category } from '../../categories/models/category.model';
import { CategoryService } from '../../categories/services/category.service';
import { Product } from '../../products/models/product.model';
import { ProductService } from '../../products/services/product';

@Component({
  selector: 'app-admin-overview',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './overview.html',
  styleUrl: './overview.css'
})
export class AdminOverview implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly categoriesApi = inject(CategoryService);

  readonly products = signal<Product[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly productsLoading = signal(true);
  readonly categoriesLoading = signal(true);
  readonly productsError = signal(false);
  readonly categoriesError = signal(false);
  readonly lowStock = computed(() => this.products().filter(product => product.stockQuantity <= 5).slice(0, 5));
  readonly recentProducts = computed(() => [...this.products()].sort((a, b) => b.productId - a.productId).slice(0, 5));
  readonly recentCategories = computed(() => [...this.categories()].sort((a, b) => b.categoryId - a.categoryId).slice(0, 5));
  readonly inventoryUnits = computed(() => this.products().reduce((total, product) => total + product.stockQuantity, 0));
  readonly inventoryValue = computed(() => this.products().reduce((total, product) => total + product.stockQuantity * product.price, 0));

  ngOnInit(): void {
    this.productsApi.getAllProducts().pipe(finalize(() => this.productsLoading.set(false))).subscribe({
      next: products => this.products.set(products),
      error: () => this.productsError.set(true)
    });
    this.categoriesApi.getAllCategories().subscribe({
      next: categories => this.categories.set(categories),
      error: () => { this.categoriesError.set(true); this.categoriesLoading.set(false); },
      complete: () => this.categoriesLoading.set(false)
    });
  }
}
