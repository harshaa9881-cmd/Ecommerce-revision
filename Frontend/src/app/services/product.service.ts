import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';

import {
  Product,
  ProductCreate,
  ProductUpdate
} from '../models/product';

import {
  ProductQueryParameters,
  PagedResult
} from '../models/product-query';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/Products`;

  // GET: api/Products
  getAllProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  // GET: api/Products/search
  searchProducts(
    query: ProductQueryParameters
  ): Observable<PagedResult<Product>> {

    let params = new HttpParams()
      .set('sortBy', query.sortBy)
      .set('sortOrder', query.sortOrder)
      .set('pageNumber', query.pageNumber)
      .set('pageSize', query.pageSize);

    if (query.searchTerm) {
      params = params.set('searchTerm', query.searchTerm);
    }

    if (query.categoryId !== undefined) {
      params = params.set('categoryId', query.categoryId);
    }

    if (query.minPrice !== undefined) {
      params = params.set('minPrice', query.minPrice);
    }

    if (query.maxPrice !== undefined) {
      params = params.set('maxPrice', query.maxPrice);
    }

    if (query.isActive !== undefined) {
      params = params.set('isActive', query.isActive);
    }

    return this.http.get<PagedResult<Product>>(
      `${this.apiUrl}/search`,
      { params }
    );
  }

  // GET: api/Products/{id}
  getProductById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  // POST: api/Products
  createProduct(product: ProductCreate): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, product);
  }

  // PUT: api/Products/{id}
  updateProduct(
    id: number,
    product: ProductUpdate
  ): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.apiUrl}/${id}`,
      product
    );
  }

  // DELETE: api/Products/{id}
  deleteProduct(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.apiUrl}/${id}`
    );
  }
}
