
import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Cart } from '../../models/cart';
import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class CartPage implements OnInit {
  private cartService = inject(CartService);

  // Temporary demo customer until authentication is implemented.
  private customerId = 1;

  cart: Cart | null = null;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart(this.customerId).subscribe({
      next: (response) => {
        this.cart = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading cart:', error);
        this.errorMessage =
          error.error?.message || 'Unable to load your cart.';
        this.isLoading = false;
      }
    });
  }

  increaseQuantity(item: Cart['items'][number]): void {
    this.updateQuantity(item, item.quantity + 1);
  }

  decreaseQuantity(item: Cart['items'][number]): void {
    if (item.quantity <= 1) {
      return;
    }

    this.updateQuantity(item, item.quantity - 1);
  }

  private updateQuantity(
    item: Cart['items'][number],
    quantity: number
  ): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateItem(
      this.customerId,
      item.cartItemId,
      quantity
    ).subscribe({
      next: () => {
        this.successMessage = 'Cart quantity updated.';
        this.loadCart();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to update cart quantity.';
      }
    });
  }

  removeItem(item: Cart['items'][number]): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.removeItem(
      this.customerId,
      item.cartItemId
    ).subscribe({
      next: () => {
        this.successMessage = 'Item removed from cart.';
        this.loadCart();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to remove cart item.';
      }
    });
  }
}
