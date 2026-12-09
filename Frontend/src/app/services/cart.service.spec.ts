
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { CartService } from './cart.service';
import { environment } from '../../environments/environment';

describe('CartService', () => {
  let service: CartService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiUrl}/Carts`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should send GET request to retrieve the cart', () => {
    service.getCart(1).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');

    request.flush({
      cartId: 1,
      customerId: 1,
      items: [],
      totalQuantity: 0,
      totalAmount: 0
    });
  });

  it('should send POST request to add an item', () => {
    service.addItem(1, 5, 2).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1/items`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      productId: 5,
      quantity: 2
    });

    request.flush({
      cartId: 1,
      customerId: 1,
      items: [],
      totalQuantity: 2,
      totalAmount: 500
    });
  });

  it('should send PUT request to update item quantity', () => {
    service.updateItem(1, 10, 3).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1/items/10`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({
      quantity: 3
    });

    request.flush({
      message: 'Cart quantity updated.'
    });
  });

  it('should send DELETE request to remove an item', () => {
    service.removeItem(1, 10).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1/items/10`);

    expect(request.request.method).toBe('DELETE');

    request.flush({
      message: 'Item removed from cart.'
    });
  });
});
