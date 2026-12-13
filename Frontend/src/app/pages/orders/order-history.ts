
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';

import { OrderService } from '../../services/order.service';
import { Order, OrderStatus } from '../../models/order';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './order-history.html'
})
export class OrderHistory implements OnInit {
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly orderService = inject(OrderService);

  orders: Order[] = [];
  isLoading = true;
  errorMessage = '';

  readonly OrderStatus = OrderStatus;

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.cdr.detectChanges();
    this.errorMessage = '';
    this.cdr.detectChanges();

    this.orderService.getOrderHistory().subscribe({
      next: orders => {
        this.orders = orders;
        this.cdr.detectChanges();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to load order history.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }
}
