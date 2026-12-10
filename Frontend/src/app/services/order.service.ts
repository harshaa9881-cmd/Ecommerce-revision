
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';
import { CheckoutRequest, Order } from '../models/order';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Orders`;

  checkout(request: CheckoutRequest): Observable<Order> {
    return this.http.post<Order>(
      `${this.apiUrl}/checkout`,
      request
    );
  }

  getOrderHistory(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  getOrderDetails(orderId: number): Observable<Order> {
    return this.http.get<Order>(
      `${this.apiUrl}/${orderId}`
    );
  }

  cancelOrder(orderId: number): Observable<unknown> {
    return this.http.post<boolean>(
      `${this.apiUrl}/${orderId}/cancel`,
      {}
    );
  }
}
