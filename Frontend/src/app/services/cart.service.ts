
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';
import { Cart } from '../models/cart';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Carts`;

  getCart(customerId: number): Observable<Cart> {
    return this.http.get<Cart>(`${this.apiUrl}/${customerId}`);
  }

  addItem(
    customerId: number,
    productId: number,
    quantity: number
  ): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/${customerId}/items`,
      { productId, quantity }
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
}
