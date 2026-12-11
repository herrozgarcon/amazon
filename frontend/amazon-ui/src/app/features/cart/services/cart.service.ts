
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

import {
  Cart,
  AddCartItemRequest,
  UpdateCartItemRequest
} from '../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'https://localhost:7214/api/cart';

  // Holds the current cart state
  private readonly cartSubject = new BehaviorSubject<Cart | null>(null);

  // Observable exposed to components
  readonly cart$: Observable<Cart | null> =
    this.cartSubject.asObservable();

  // Get the current cart from the backend
  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Add a product to the cart
  addItem(request: AddCartItemRequest): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/items`,
      request
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Update product quantity
  updateItem(
    cartItemId: number,
    request: UpdateCartItemRequest
  ): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.apiUrl}/items/${cartItemId}`,
      request
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Remove a product from the cart
  removeItem(cartItemId: number): Observable<Cart> {
    return this.http.delete<Cart>(
      `${this.apiUrl}/items/${cartItemId}`
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }
}
