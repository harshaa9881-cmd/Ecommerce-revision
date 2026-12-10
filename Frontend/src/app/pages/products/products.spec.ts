
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { of } from 'rxjs';

import { Products } from './products';

import { Product } from '../../models/product';
import { Cart } from '../../models/cart';

import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../services/category.service';
import { CartService } from '../../services/cart.service';
import { AuthService } from '../../services/auth.service';

import { ProductQueryParameters, PagedResult } from '../../models/product-query';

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

  const mockPagedProducts: PagedResult<Product> = {
    items: mockProducts,
    totalCount: 3,
    pageNumber: 1,
    pageSize: 8,
    totalPages: 1,
    hasPreviousPage: false,
    hasNextPage: false
  };

  const mockCart: Cart = {
    cartId: 1,
    customerId: 1,
    items: [],
    totalQuantity: 1,
    totalAmount: 55000
  };

  const productServiceMock = {
    searchProducts: vi.fn(),
    getAllProducts: vi.fn()
  };

  const categoryServiceMock = {
    getAllCategories: vi.fn()
  };

  const cartServiceMock = {
    addItem: vi.fn()
  };

  const authServiceMock = {
    isAdmin: false,
    customerId: 1
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    productServiceMock.searchProducts.mockReturnValue(
      of(mockPagedProducts)
    );

    categoryServiceMock.getAllCategories.mockReturnValue(of([]));

    cartServiceMock.addItem.mockReturnValue(of(mockCart));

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
        },
        {
          provide: CartService,
          useValue: cartServiceMock
        },
        {
          provide: AuthService,
          useValue: authServiceMock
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

  it('should call ProductService search API to load products', () => {
    expect(productServiceMock.searchProducts).toHaveBeenCalled();
  });

  it('should load products from the paginated API response', () => {
    expect(component.products.length).toBe(3);
    expect(component.products[0].productName).toBe('Laptop');
  });

  it('should display the product heading', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Our Products');
  });

  it('should send the default search parameters to the API', () => {
    expect(productServiceMock.searchProducts).toHaveBeenCalledWith({
      searchTerm: undefined,
      categoryId: undefined,
      minPrice: undefined,
      maxPrice: undefined,
      isActive: true,
      sortBy: 'ProductName',
      sortOrder: 'asc',
      pageNumber: 1,
      pageSize: 8
    });
  });

  it('should update pagination details from the API response', () => {
    expect(component.totalCount).toBe(3);
    expect(component.totalPages).toBe(1);
    expect(component.pageNumber).toBe(1);
    expect(component.pageSize).toBe(8);
  });

  it('should send search text to the API', () => {
    component.searchText = 'Laptop';

    component.loadProducts();

    expect(productServiceMock.searchProducts).toHaveBeenLastCalledWith(
      expect.objectContaining({
        searchTerm: 'Laptop',
        pageNumber: 1
      })
    );
  });

  it('should send category filter to the API', () => {
    component.filterCategoryId = 2;

    component.onFilterChange();

    expect(productServiceMock.searchProducts).toHaveBeenLastCalledWith(
      expect.objectContaining({
        categoryId: 2
      })
    );
  });

  it('should send price filters to the API', () => {
    component.minPrice = 1000;
    component.maxPrice = 30000;

    component.onFilterChange();

    expect(productServiceMock.searchProducts).toHaveBeenLastCalledWith(
      expect.objectContaining({
        minPrice: 1000,
        maxPrice: 30000
      })
    );
  });

  it('should send sorting options to the API', () => {
    component.sortBy = 'Price';
    component.sortOrder = 'desc';

    component.onFilterChange();

    expect(productServiceMock.searchProducts).toHaveBeenLastCalledWith(
      expect.objectContaining({
        sortBy: 'Price',
        sortOrder: 'desc'
      })
    );
  });

  it('should reset to the first page when filters change', () => {
    component.pageNumber = 3;

    component.onFilterChange();

    expect(component.pageNumber).toBe(1);
  });

  it('should load the selected page', () => {
    component.totalPages = 3;

    productServiceMock.searchProducts.mockReturnValueOnce(
      of({
        ...mockPagedProducts,
        pageNumber: 2
      })
    );

    component.changePage(2);

    expect(component.pageNumber).toBe(2);

    expect(productServiceMock.searchProducts).toHaveBeenLastCalledWith(
      expect.objectContaining({
        pageNumber: 2
      })
    );
  });

  it('should not load an invalid page', () => {
    component.totalPages = 3;

    component.changePage(4);

    expect(component.pageNumber).toBe(1);
  });

  it('should clear all filters and restore default search settings', () => {
    component.searchText = 'Laptop';
    component.filterCategoryId = 2;
    component.minPrice = 1000;
    component.maxPrice = 30000;
    component.sortBy = 'Price';
    component.sortOrder = 'desc';
    component.pageNumber = 2;

    component.clearFilters();

    expect(component.searchText).toBe('');
    expect(component.filterCategoryId).toBeNull();
    expect(component.minPrice).toBeNull();
    expect(component.maxPrice).toBeNull();
    expect(component.sortBy).toBe('ProductName');
    expect(component.sortOrder).toBe('asc');
    expect(component.pageNumber).toBe(1);
  });

  it('should add a product to cart and update cart count', () => {
    component.onAddToCart(mockProducts[0]);

    expect(cartServiceMock.addItem).toHaveBeenCalledWith(1, 1, 1);
    expect(component.cartCount).toBe(1);
    expect(component.cartMessage).toBe('Laptop added to cart.');
  });

  it('should stop loading after products are received', () => {
    expect(component.isLoading).toBe(false);
  });

  it('should keep the error message empty after successful loading', () => {
    expect(component.errorMessage).toBe('');
  });
});
