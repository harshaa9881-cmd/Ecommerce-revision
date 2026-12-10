import { ComponentFixture, TestBed } from '@angular/core/testing';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { ProductCard } from '../../components/product-card/product-card';
import { Product } from '../../models/product';

describe('ProductCard', () => {
  let component: ProductCard;
  let fixture: ComponentFixture<ProductCard>;

  const mockProduct: Product = {
    productId: 1,
    productName: 'Laptop',
    description: 'High performance laptop',
    price: 55000,
    stockQuantity: 10,
    categoryId: 1,
    isActive: true
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductCard],
      providers: [provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductCard);
    component = fixture.componentInstance;

    fixture.componentRef.setInput('product', mockProduct);
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should display product name', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Laptop');
  });

  it('should display product price in INR format', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('55,000.00');
  });

  it('should emit product when Add to Cart is clicked', () => {
    const emitSpy = vi.spyOn(component.addToCart, 'emit');

    const button: HTMLButtonElement =
      fixture.nativeElement.querySelector('button');

    button.click();

    expect(emitSpy).toHaveBeenCalledWith(mockProduct);
  });

  it('should disable Add to Cart when stock is zero', () => {
    fixture.componentRef.setInput('product', {
      ...mockProduct,
      stockQuantity: 0
    });

    fixture.detectChanges();

    const button: HTMLButtonElement =
      fixture.nativeElement.querySelector('button');

    expect(button.disabled).toBe(true);
  });
});
