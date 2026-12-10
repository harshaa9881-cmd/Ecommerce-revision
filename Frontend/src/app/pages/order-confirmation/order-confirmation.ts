
import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe} from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { OrderService } from '../../services/order.service';
import { Order, OrderStatus, PaymentStatus } from '../../models/order';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './order-confirmation.html'
})
export class OrderConfirmation implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly orderService = inject(OrderService);

  order: Order | null = null;
  errorMessage = '';
  isLoading = true;

  readonly OrderStatus = OrderStatus;
  readonly PaymentStatus = PaymentStatus;

  ngOnInit(): void {
    const orderId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(orderId) || orderId <= 0) {
      this.errorMessage = 'Invalid order number.';
      this.isLoading = false;
      return;
    }

    this.orderService.getOrderDetails(orderId).subscribe({
      next: order => {
        this.order = order;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load your order confirmation.';
        this.isLoading = false;
      }
    });
  }
}
