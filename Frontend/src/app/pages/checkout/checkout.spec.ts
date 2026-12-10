
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { Checkout } from './checkout';
import { AuthService } from '../../services/auth.service';
import { CartService } from '../../services/cart.service';
import { OrderService } from '../../services/order.service';
import { Cart } from '../../models/cart';

describe('Checkout', () => {
  let fixture: ComponentFixture<Checkout>;
  let component: Checkout;
  let router: Router;

  const cart: Cart = {
    cartId: 1,
    customerId: 1,
    totalQuantity: 2,
    totalAmount: 200,
    items: [
      {
        cartItemId: 1,
        productId: 1,
        productName: 'Test Product',
        unitPrice: 100,
        quantity: 2,
        subtotal: 200
      }
    ]
  };

  const authMock = {
    customerId: 1
  };

  const cartMock = {
    getCart: vi.fn(),
    clearCart: vi.fn()
  };

  const orderMock = {
    checkout: vi.fn()
  };

  beforeEach(async () => {
    cartMock.getCart.mockReset();
    cartMock.getCart.mockReturnValue(of(cart));

    cartMock.clearCart.mockReset();
    orderMock.checkout.mockReset();

    await TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authMock },
        { provide: CartService, useValue: cartMock },
        { provide: OrderService, useValue: orderMock }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture = TestBed.createComponent(Checkout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the checkout component', () => {
    expect(component).toBeTruthy();
  });

  it('should load the customers cart', () => {
    expect(cartMock.getCart).toHaveBeenCalledWith(1);
    expect(component.cart).toEqual(cart);
    expect(component.isLoading).toBe(false);
  });

  it('should calculate the order total from the cart', () => {
    expect(component.totalAmount).toBe(200);
    expect(component.totalQuantity).toBe(2);
  });

  it('should start with invalid required delivery fields', () => {
    expect(component.form.invalid).toBe(true);
  });

  it('should allow adding and removing address lines', () => {
    component.addAddressLine();

    expect(component.addressLines.length).toBe(2);

    component.removeAddressLine(1);

    expect(component.addressLines.length).toBe(1);
  });

  it('should not submit an invalid checkout form', () => {
    component.submitCheckout();

    expect(orderMock.checkout).not.toHaveBeenCalled();
    expect(component.form.touched).toBe(true);
  });

  it('should submit a valid checkout request', () => {
    component.addAddressLine();

    component.form.setValue({
      addressLines: ['12 Test Street', 'Near Test Park'],
      city: 'Chennai',
      state: 'Tamil Nadu',
      postalCode: '600001',
      country: 'India',
      paymentMethod: 1
    });

    orderMock.checkout.mockReturnValue(of({ orderId: 25 }));

    component.submitCheckout();

    expect(orderMock.checkout).toHaveBeenCalledWith(
      expect.objectContaining({
        addressLine: '12 Test Street, Near Test Park',
        city: 'Chennai',
        state: 'Tamil Nadu',
        postalCode: '600001',
        country: 'India',
        paymentMethod: 1
      })
    );

    expect(cartMock.clearCart).toHaveBeenCalled();

    expect(router.navigate).toHaveBeenCalledWith([
      '/order-confirmation',
      25
    ]);
  });

  it('should display an API error when checkout fails', () => {
    component.form.setValue({
      addressLines: ['12 Test Street'],
      city: 'Chennai',
      state: 'Tamil Nadu',
      postalCode: '600001',
      country: 'India',
      paymentMethod: 1
    });

    orderMock.checkout.mockReturnValue(
      throwError(() => ({
        error: { message: 'Insufficient stock' }
      }))
    );

    component.submitCheckout();

    expect(component.errorMessage).toBe('Insufficient stock');
    expect(component.isSubmitting).toBe(false);
  });
});
