import { ComponentFixture, TestBed } from '@angular/core/testing';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { Inventory } from './inventory';
import { Product } from '../../models/product';
import { ProductService } from '../../services/product.service';

describe('Inventory', () => {
  let component: Inventory;
  let fixture: ComponentFixture<Inventory>;
  let productService: {
    getAllProducts: ReturnType<typeof vi.fn>;
    updateProduct: ReturnType<typeof vi.fn>;
  };

  const mockProducts: Product[] = [
    {
      productId: 1,
      productName: 'Wireless Mouse',
      description: 'Wireless mouse',
      price: 799,
      stockQuantity: 20,
      categoryId: 1,
      isActive: true,
      category: {
        categoryId: 1,
        categoryName: 'Electronics',
        description: null,
        isActive: true
      }
    },
    {
      productId: 2,
      productName: 'Keyboard',
      description: 'Mechanical keyboard',
      price: 1500,
      stockQuantity: 3,
      categoryId: 1,
      isActive: true
    },
    {
      productId: 3,
      productName: 'Monitor',
      description: 'LED monitor',
      price: 8000,
      stockQuantity: 0,
      categoryId: 1,
      isActive: true
    }
  ];

  beforeEach(async () => {
    productService = {
      getAllProducts: vi.fn().mockReturnValue(of(mockProducts)),
      updateProduct: vi.fn().mockReturnValue(
        of({ message: 'Product updated successfully.' })
      )
    };

    await TestBed.configureTestingModule({
      imports: [Inventory],
      providers: [
        {
          provide: ProductService,
          useValue: productService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Inventory);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load products when the component initializes', () => {
    expect(productService.getAllProducts).toHaveBeenCalled();
    expect(component.products()).toHaveLength(3);
  });

  it('should calculate inventory summary values', () => {
    expect(component.totalProducts()).toBe(3);
    expect(component.totalAvailableStock()).toBe(23);
    expect(component.lowStockCount()).toBe(1);
    expect(component.outOfStockCount()).toBe(1);
  });

  it('should display product names in the inventory table', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Wireless Mouse');
    expect(element.textContent).toContain('Keyboard');
    expect(element.textContent).toContain('Monitor');
  });

  it('should identify low-stock products', () => {
    expect(component.getStockStatus(3)).toBe('Low Stock');
  });

  it('should identify out-of-stock products', () => {
    expect(component.getStockStatus(0)).toBe('Out of Stock');
  });

  it('should identify products with sufficient stock', () => {
    expect(component.getStockStatus(20)).toBe('In Stock');
  });

  it('should update stock using the existing product API', () => {
    const product = mockProducts[0];

    component.onStockChange(product.productId, 35);
    component.saveStock(product);

    expect(productService.updateProduct).toHaveBeenCalledWith(
      1,
      {
        productName: 'Wireless Mouse',
        description: 'Wireless mouse',
        price: 799,
        stockQuantity: 35,
        categoryId: 1,
        isActive: true
      }
    );

    expect(component.products()[0].stockQuantity).toBe(35);
    expect(component.successMessage()).toContain('updated successfully');
  });

  it('should not send an update when the quantity has not changed', () => {
    const product = mockProducts[0];

    component.saveStock(product);

    expect(productService.updateProduct).not.toHaveBeenCalled();
  });

  it('should display an error when inventory loading fails', () => {
    productService.getAllProducts.mockReturnValue(
      throwError(() => new Error('Network error'))
    );

    component.loadInventory();

    expect(component.errorMessage()).toContain('unexpected error');
    expect(component.isLoading()).toBe(false);
  });

  it('should display an error when stock update fails', () => {
    productService.updateProduct.mockReturnValue(
      throwError(() => new Error('Update failed'))
    );

    const product = mockProducts[0];

    component.onStockChange(product.productId, 30);
    component.saveStock(product);

    expect(component.errorMessage()).toContain('unexpected error');
    expect(component.isSaving()).toBe(null);
  });
});
