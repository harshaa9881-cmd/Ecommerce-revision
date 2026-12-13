
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CurrencyPipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { Cart } from '../../models/cart';
import { AuthService } from '../../services/auth.service';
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
  private authService = inject(AuthService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  cart: Cart | null = null;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCart();
  }

  private get customerId(): number | null {
    return this.authService.customerId;
  }

  loadCart(): void {
    const customerId = this.customerId;

    if (!customerId) {
      this.router.navigate(['/login']);
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.cdr.detectChanges();

    this.cartService.getCart(customerId).subscribe({
      next: response => {
        this.cart = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Cart not found.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  increaseQuantity(item: Cart['items'][number]): void {
    this.updateQuantity(item, item.quantity + 1);
  }

  decreaseQuantity(item: Cart['items'][number]): void {
    if (item.quantity <= 1) return;

    this.updateQuantity(item, item.quantity - 1);
  }

  private updateQuantity(
    item: Cart['items'][number],
    quantity: number
  ): void {
    const customerId = this.customerId;

    if (!customerId) {
      this.router.navigate(['/login']);
      return;
    }

    this.cartService.updateItem(
      customerId,
      item.cartItemId,
      quantity
    ).subscribe({
      next: () => {
        this.successMessage = 'Cart quantity updated.';
        this.loadCart();
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to update cart quantity.';
        this.cdr.detectChanges();
      }
    });
  }

  removeItem(item: Cart['items'][number]): void {
    const customerId = this.customerId;

    if (!customerId) {
      this.router.navigate(['/login']);
      return;
    }

    this.cartService.removeItem(
      customerId,
      item.cartItemId
    ).subscribe({
      next: () => {
        this.successMessage = 'Item removed from cart.';
        this.loadCart();
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to remove item from cart.';
        this.cdr.detectChanges();
      }
    });
  }
}
