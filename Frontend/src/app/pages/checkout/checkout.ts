
import { Component, OnInit, inject } from '@angular/core';
import {
  CurrencyPipe
} from '@angular/common';
import {
  FormArray,
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth.service';
import { CartService } from '../../services/cart.service';
import { OrderService } from '../../services/order.service';
import { Cart } from '../../models/cart';
import {
  CheckoutRequest,
  PaymentMethod
} from '../../models/order';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [ReactiveFormsModule, CurrencyPipe, RouterLink],
  templateUrl: './checkout.html'
})
export class Checkout implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly cartService = inject(CartService);
  private readonly orderService = inject(OrderService);
  private readonly router = inject(Router);

  cart: Cart | null = null;
  isLoading = true;
  isSubmitting = false;
  errorMessage = '';

  readonly paymentMethods = [
    { label: 'Card', value: PaymentMethod.Card },
    { label: 'UPI', value: PaymentMethod.UPI },
    { label: 'Net Banking', value: PaymentMethod.NetBanking },
    {
      label: 'Cash on Delivery',
      value: PaymentMethod.CashOnDelivery
    }
  ];

  readonly form = this.fb.group({
    addressLines: this.fb.array([
      this.fb.control('', {
        validators: [Validators.required, Validators.maxLength(250)]
      })
    ]),
    city: ['', [Validators.required, Validators.maxLength(100)]],
    state: ['', [Validators.required, Validators.maxLength(100)]],
    postalCode: [
      '',
      [
        Validators.required,
        Validators.maxLength(15),
        Validators.pattern(/^[a-zA-Z0-9 -]+$/)
      ]
    ],
    country: ['', [Validators.required, Validators.maxLength(100)]],
    paymentMethod: [
      PaymentMethod.Card,
      Validators.required
    ]
  });

  get addressLines(): FormArray {
    return this.form.controls.addressLines;
  }

  get totalAmount(): number {
    return this.cart?.totalAmount ?? 0;
  }

  get totalQuantity(): number {
    return this.cart?.totalQuantity ?? 0;
  }

  ngOnInit(): void {
    const customerId = this.authService.customerId;

    if (!customerId) {
      this.router.navigate(['/login']);
      return;
    }

    this.cartService.getCart(customerId).subscribe({
      next: cart => {
        this.cart = cart;
        this.isLoading = false;

        if (!cart.items.length) {
          this.errorMessage = 'Your cart is empty.';
        }
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to load your cart.';
        this.isLoading = false;
      }
    });
  }

  addAddressLine(): void {
    this.addressLines.push(
      this.fb.control('', [
        Validators.required,
        Validators.maxLength(250)
      ])
    );
  }

  removeAddressLine(index: number): void {
    if (this.addressLines.length > 1) {
      this.addressLines.removeAt(index);
    }
  }

  submitCheckout(): void {
    this.errorMessage = '';

    if (this.form.invalid || !this.cart?.items.length) {
      this.form.markAllAsTouched();
      return;
    }

    const customerId = this.authService.customerId;

    if (!customerId) {
      this.router.navigate(['/login']);
      return;
    }

    const values = this.form.getRawValue();

    const request: CheckoutRequest = {
      addressLine: values.addressLines
        .map(line => (line ?? '').trim())
        .filter(line => line.length > 0)
        .join(', '),
      city: values.city!.trim(),
      state: values.state!.trim(),
      postalCode: values.postalCode!.trim(),
      country: values.country!.trim(),
      paymentMethod: values.paymentMethod!
    };

    this.isSubmitting = true;

    this.orderService.checkout(request).subscribe({
      next: order => {
        this.cartService.clearCart();
        this.router.navigate([
          '/order-confirmation',
          order.orderId
        ]);
      },
      error: error => {
        this.errorMessage =
          error.error?.message ||
          'Checkout failed. Please try again.';
        this.isSubmitting = false;
      }
    });
  }
}
