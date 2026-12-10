
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, map, tap } from 'rxjs';

import { environment } from '../../environments/environment';
import { Cart } from '../models/cart';

@Injectable({ providedIn: 'root' })
export class CartService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Carts`;

  private cartSubject = new BehaviorSubject<Cart | null>(null);

  // Shared cart state for components
  readonly cart$ = this.cartSubject.asObservable();

  // Reactive cart count for the header
  readonly cartCount$ = this.cart$.pipe(
    map(cart => cart?.totalQuantity ?? 0)
  );

  getCart(customerId: number): Observable<Cart> {
    return this.http.get<Cart>(`${this.apiUrl}/${customerId}`).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  addItem(
    customerId: number,
    productId: number,
    quantity: number
  ): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/${customerId}/items`,
      { productId, quantity }
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  updateItem(
    customerId: number,
    cartItemId: number,
    quantity: number
  ): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.apiUrl}/${customerId}/items/${cartItemId}`,
      { quantity }
    );
  }

  removeItem(
    customerId: number,
    cartItemId: number
  ): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.apiUrl}/${customerId}/items/${cartItemId}`
    );
  }

  clearCart(): void {
    this.cartSubject.next(null);
  }
}
