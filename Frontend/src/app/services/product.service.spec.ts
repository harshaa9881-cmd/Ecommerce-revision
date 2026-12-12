import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { ProductService } from './product.service';
import { environment } from '../../environments/environment';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiUrl}/Products`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should map nested inventory quantity to stockQuantity', () => {
    let result: any;

    service.getAllProducts().subscribe(products => {
      result = products;
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush([
      {
        productId: 1,
        productName: 'Wireless Mouse',
        description: 'Wireless mouse',
        price: 799,
        categoryId: 1,
        isActive: true,
        inventory: {
          productId: 1,
          quantityAvailable: 25,
          lastUpdated: '2026-12-12T10:00:00Z'
        }
      }
    ]);

    expect(result[0].stockQuantity).toBe(25);
    expect(result[0].inventory.quantityAvailable).toBe(25);
  });

  it('should default stockQuantity to zero when inventory is missing', () => {
    let result: any;

    service.getAllProducts().subscribe(products => {
      result = products;
    });

    const request = httpMock.expectOne(apiUrl);

    request.flush([
      {
        productId: 2,
        productName: 'Keyboard',
        description: null,
        price: 1200,
        categoryId: 1,
        isActive: true
      }
    ]);

    expect(result[0].stockQuantity).toBe(0);
  });

  it('should send PUT request with updated product details and stock', () => {
    const update = {
      productName: 'Wireless Mouse',
      description: 'Wireless mouse',
      price: 799,
      stockQuantity: 40,
      categoryId: 1,
      isActive: true
    };

    service.updateProduct(1, update).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(update);

    request.flush({
      message: 'Product updated successfully.'
    });
  });
});
