import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import {Router, RouterLink} from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../auth/services/auth';
import { Category } from '../../categories/models/category.model';
import { CategoryService } from '../../categories/services/category.service';
import { Product } from '../../products/models/product.model';
import { ProductService } from '../../products/services/product';

@Component({
  selector: 'app-customer-dashboard',
  standalone: true,
  imports: [CurrencyPipe,RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);

  readonly currentUser = this.auth.getCurrentUser();
  readonly products = signal<Product[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');
  readonly searchTerm = signal('');


  readonly selectedCategory = signal<number | null>(null);
  readonly filteredProducts = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const category = this.selectedCategory();
    return this.products().filter(product => (!category || product.categoryId === category) && (!term || product.name.toLowerCase().includes(term) || (product.description ?? '').toLowerCase().includes(term)));
  });

  ngOnInit(): void {
    this.productService.getAllProducts().pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: products => this.products.set(products),
      error: error => this.errorMessage.set(error.status === 0 ? 'The store is temporarily unavailable. Please try again later.' : 'Products could not be loaded.')
    });
    this.categoryService.getAllCategories().subscribe({ next: categories => this.categories.set(categories) });
  }

  categoryName(id: number): string { return this.categories().find(category => category.categoryId === id)?.name ?? 'Shop'; }
  chooseCategory(id: number | null): void { this.selectedCategory.set(id); }

  logout(): void {
    this.auth.logout();
    void this.router.navigate(['/login']);
  }
}
