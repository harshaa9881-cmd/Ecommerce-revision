
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { of, throwError } from 'rxjs';
import { CartPage } from './cart';
import { Cart } from '../../models/cart';
import { CartService } from '../../services/cart.service';
import { AuthService } from '../../services/auth.service';
import { provideRouter, Router } from '@angular/router';

describe('CartPage', () => {
  let component: CartPage;
  let fixture: ComponentFixture<CartPage>;

  const mockCart: Cart = {
    cartId: 1,
    customerId: 1,
    totalQuantity: 3,
    totalAmount: 75000,
    items: [
      {
        cartItemId: 10,
        productId: 1,
        productName: 'Laptop',
        unitPrice: 25000,
        quantity: 3,
        subtotal: 75000
      }
    ]
  };

  const cartServiceMock = {
    getCart: vi.fn(),
    updateItem: vi.fn(),
    removeItem: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();
    cartServiceMock.getCart.mockReturnValue(
      of({
        ...mockCart,
        items: [...mockCart.items]
      })
    );
    cartServiceMock.updateItem.mockReturnValue(
      of({ message: 'Cart quantity updated.' })
    );
    cartServiceMock.removeItem.mockReturnValue(
      of({ message: 'Item removed from cart.' })
    );

    await TestBed.configureTestingModule({
      imports: [CartPage],
      providers: [
        provideRouter([]),
        {
          provide: CartService,
          useValue: cartServiceMock
        },
        {
          provide: AuthService,
          useValue: {
            customerId: 1
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CartPage);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the cart component', () => {
    expect(component).toBeTruthy();
  });

  it('should call CartService to load the cart', () => {
    expect(cartServiceMock.getCart).toHaveBeenCalledWith(1);
  });

  it('should load cart items from the service response', () => {
    expect(component.cart).toEqual(mockCart);
    expect(component.cart?.items.length).toBe(1);
    expect(component.cart?.totalQuantity).toBe(3);
  });

  it('should display the shopping cart heading', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Shopping Cart');
  });

  it('should display the product name in the cart', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Laptop');
  });

  it('should display the empty cart message when there are no items', () => {
    const emptyCart: Cart = {
      cartId: 1,
      customerId: 1,
      items: [],
      totalQuantity: 0,
      totalAmount: 0
    };

    // Configure the empty response before creating the component.
    cartServiceMock.getCart.mockReturnValue(of(emptyCart));

    // Destroy the fixture created by beforeEach.
    fixture.destroy();

    // Create a fresh component with the empty cart response.
    fixture = TestBed.createComponent(CartPage);
    component = fixture.componentInstance;

    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;

    expect(component.cart?.items.length).toBe(0);
    expect(element.textContent).toContain('Your cart is empty');
    expect(element.textContent).toContain('Browse Products');
    expect(element.textContent).not.toContain('Laptop');
  });

  it('should increase item quantity through CartService', () => {
    component.increaseQuantity(mockCart.items[0]);

    expect(cartServiceMock.updateItem).toHaveBeenCalledWith(1, 10, 4);
    expect(component.successMessage).toBe('Cart quantity updated.');
  });

  it('should decrease item quantity through CartService', () => {
    const item = {
      ...mockCart.items[0],
      quantity: 2
    };

    component.decreaseQuantity(item);

    expect(cartServiceMock.updateItem).toHaveBeenCalledWith(1, 10, 1);
  });

  it('should not decrease quantity below one', () => {
    const item = {
      ...mockCart.items[0],
      quantity: 1
    };

    component.decreaseQuantity(item);

    expect(cartServiceMock.updateItem).not.toHaveBeenCalled();
  });

  it('should remove an item through CartService', () => {
    component.removeItem(mockCart.items[0]);

    expect(cartServiceMock.removeItem).toHaveBeenCalledWith(1, 10);
    expect(component.successMessage).toBe('Item removed from cart.');
  });

  it('should display an error when cart loading fails', () => {
    vi.spyOn(console, 'error').mockImplementation(() => { });

    cartServiceMock.getCart.mockReturnValue(
      throwError(() => ({
        error: { message: 'Cart not found.' }
      }))
    );

    component.loadCart();

    expect(component.errorMessage).toBe('Cart not found.');
    expect(component.isLoading).toBe(false);
  });

  it('should display an error when updating quantity fails', () => {
    cartServiceMock.updateItem.mockReturnValue(
      throwError(() => ({
        error: { message: 'Insufficient stock.' }
      }))
    );

    component.increaseQuantity(mockCart.items[0]);

    expect(component.errorMessage).toBe('Insufficient stock.');
  });

  it('should display an error when removing an item fails', () => {
    cartServiceMock.removeItem.mockReturnValue(
      throwError(() => ({
        error: { message: 'Unable to remove item.' }
      }))
    );

    component.removeItem(mockCart.items[0]);

    expect(component.errorMessage).toBe('Unable to remove item.');
  });

  it('should navigate to login when customer ID is unavailable', () => {
    const router = TestBed.inject(Router);
    const navigateSpy = vi.spyOn(router, 'navigate');

    vi.spyOn(TestBed.inject(AuthService), 'customerId', 'get')
      .mockReturnValue(null);

    component.loadCart();

    expect(navigateSpy).toHaveBeenCalledWith(['/login']);
  });

});
