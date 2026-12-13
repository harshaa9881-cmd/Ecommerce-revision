
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { OrderService } from '../../services/order.service';
import {
  Order,
  OrderStatus,
  PaymentStatus
} from '../../models/order';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './order-details.html'
})
export class OrderDetails implements OnInit {
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly route = inject(ActivatedRoute);
  private readonly orderService = inject(OrderService);

  order: Order | null = null;
  isLoading = true;
  isCancelling = false;
  errorMessage = '';
  successMessage = '';

  readonly OrderStatus = OrderStatus;
  readonly PaymentStatus = PaymentStatus;

  get canCancel(): boolean {
    return !!this.order &&
      this.order.orderStatus !== OrderStatus.Shipped &&
      this.order.orderStatus !== OrderStatus.Delivered &&
      this.order.orderStatus !== OrderStatus.Cancelled;
  }

  ngOnInit(): void {
    const orderId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(orderId) || orderId <= 0) {
      this.errorMessage = 'Invalid order number.';
      this.cdr.detectChanges();
      this.isLoading = false;
      this.cdr.detectChanges();
      return;
    }

    this.loadOrder(orderId);
  }

  loadOrder(orderId: number): void {
    this.orderService.getOrderDetails(orderId).subscribe({
      next: order => {
        this.order = order;
        this.cdr.detectChanges();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to load order details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  cancelOrder(): void {
    if (!this.order || !this.canCancel || this.isCancelling) {
      return;
    }

    const orderId = this.order.orderId;

    if (!confirm('Are you sure you want to cancel this order?')) {
      return;
    }

    this.isCancelling = true;
    this.cdr.detectChanges();
    this.errorMessage = '';
    this.cdr.detectChanges();
    this.successMessage = '';
    this.cdr.detectChanges();

    this.orderService.cancelOrder(orderId).subscribe({
      next: () => {
        this.successMessage = 'Order cancelled successfully.';
        this.cdr.detectChanges();
        this.loadOrder(orderId);
        this.isCancelling = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to cancel this order.';
        this.isCancelling = false;
        this.cdr.detectChanges();
      }
    });
  }
}
