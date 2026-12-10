
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { OrderService } from './order.service';
import { environment } from '../../environments/environment';
import { CheckoutRequest, PaymentMethod } from '../models/order';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiUrl}/Orders`;

  const checkoutRequest: CheckoutRequest = {
    addressLine: '12 Test Street',
    city: 'Chennai',
    state: 'Tamil Nadu',
    postalCode: '600001',
    country: 'India',
    paymentMethod: PaymentMethod.Card
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should submit checkout request', () => {
    service.checkout(checkoutRequest).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/checkout`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(checkoutRequest);

    request.flush({
      orderId: 1,
      totalAmount: 200,
      items: []
    });
  });

  it('should retrieve order history', () => {
    service.getOrderHistory().subscribe();

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush([]);
  });

  it('should retrieve order details', () => {
    service.getOrderDetails(10).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/10`);

    expect(request.request.method).toBe('GET');

    request.flush({
      orderId: 10,
      totalAmount: 200,
      items: []
    });
  });

  it('should send cancellation request', () => {
    service.cancelOrder(10).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/10/cancel`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({});

    request.flush({ message: 'Order cancelled successfully.' });
  });

  it('should propagate checkout API errors', () => {
    let receivedError: unknown;

    service.checkout(checkoutRequest).subscribe({
      error: error => receivedError = error
    });

    const request = httpMock.expectOne(`${apiUrl}/checkout`);

    request.flush(
      { message: 'Insufficient stock' },
      { status: 409, statusText: 'Conflict' }
    );

    expect(receivedError).toBeTruthy();
  });
});
