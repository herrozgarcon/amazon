
import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Product } from '../models/product.model';
import { ProductService } from '../services/product';
import { CartService } from '../../cart/services/cart.service';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails implements OnInit {

  private readonly route = inject(ActivatedRoute);
  private readonly productService = inject(ProductService);
  private readonly cartService = inject(CartService);

  readonly product = signal<Product | null>(null);
  readonly quantity = signal(1);
  readonly isLoading = signal(true);
  readonly isAdding = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  ngOnInit(): void {
    const productId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(productId) || productId <= 0) {
      this.errorMessage.set('Invalid product ID.');
      this.isLoading.set(false);
      return;
    }

    this.productService.getProductById(productId).subscribe({
      next: product => this.product.set(product),
      error: () => this.errorMessage.set('Product could not be loaded.'),
      complete: () => this.isLoading.set(false)
    });
  }

  increaseQuantity(): void {
    const product = this.product();

    if (product && this.quantity() < product.stockQuantity) {
      this.quantity.update(value => value + 1);
    }
  }

  decreaseQuantity(): void {
    if (this.quantity() > 1) {
      this.quantity.update(value => value - 1);
    }
  }

  addToCart(): void {
    const product = this.product();

    if (!product || this.isAdding()) return;

    this.isAdding.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.cartService.addItem({
      productId: product.productId,
      quantity: this.quantity()
    }).subscribe({
      next: () => this.successMessage.set('Product added to your cart!'),
      error: error => {
        this.errorMessage.set(
          error.error?.message ?? 'Unable to add product to cart.'
        );
        this.isAdding.set(false);
      },
      complete: () => this.isAdding.set(false)
    });
  }
}
