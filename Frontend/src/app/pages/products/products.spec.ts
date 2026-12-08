import { ComponentFixture, TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { Products } from './products';
import { Product } from '../../models/product';
import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../services/category.service';

describe('Products', () => {
  let component: Products;
  let fixture: ComponentFixture<Products>;

  const mockProducts: Product[] = [
    {
      productId: 1,
      productName: 'Laptop',
      description: 'High performance laptop',
      price: 55000,
      stockQuantity: 10,
      categoryId: 1,
      isActive: true
    },
    {
      productId: 2,
      productName: 'Mobile',
      description: 'Smartphone with excellent camera',
      price: 25000,
      stockQuantity: 15,
      categoryId: 2,
      isActive: true
    },
    {
      productId: 3,
      productName: 'Headphones',
      description: 'Wireless headphones',
      price: 3000,
      stockQuantity: 0,
      categoryId: 1,
      isActive: true
    }
  ];

  const productServiceMock = {
    getAllProducts: vi.fn()
  };
  const categoryServiceMock = {
    getAllCategories: vi.fn()
  };

  beforeEach(async () => {
    productServiceMock.getAllProducts.mockReturnValue(of(mockProducts));
    categoryServiceMock.getAllCategories.mockReturnValue(of([]));

    await TestBed.configureTestingModule({
      imports: [Products],
      providers: [
        {
          provide: ProductService,
          useValue: productServiceMock
        },
        {
          provide: CategoryService,
          useValue: categoryServiceMock
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Products);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should call ProductService to load products', () => {
    expect(productServiceMock.getAllProducts).toHaveBeenCalled();
  });

  it('should load three products from the API response', () => {
    expect(component.products.length).toBe(3);
    expect(component.products[0].productName).toBe('Laptop');
  });

  it('should display the product heading', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Our Products');
  });

  it('should filter products by search text', () => {
    component.searchText = 'Laptop';

    expect(component.filteredProducts.length).toBe(1);
    expect(component.filteredProducts[0].productName).toBe('Laptop');
  });

  it('should return no products for unmatched search text', () => {
    component.searchText = 'Tablet';

    expect(component.filteredProducts.length).toBe(0);
  });

  it('should increment cart count when a product is added', () => {
    component.onAddToCart(mockProducts[0]);

    expect(component.cartCount).toBe(1);
  });

  it('should load products successfully', () => {
    expect(component.products.length).toBe(3);
    expect(component.isLoading).toBe(false);
    expect(component.errorMessage).toBe('');
  });

  it('should stop loading after products are received', () => {
    expect(component.isLoading).toBe(false);
  });
});
