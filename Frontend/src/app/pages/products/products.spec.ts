import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Products } from './products';

describe('Products', () => {

  let component: Products;
  let fixture: ComponentFixture<Products>;

  beforeEach(async () => {

    await TestBed.configureTestingModule({
      imports: [Products]
    }).compileComponents();

    fixture = TestBed.createComponent(Products);

    component = fixture.componentInstance;

    fixture.detectChanges();

  });

  it('should create the component', () => {

    expect(component).toBeTruthy();

  });

  it('should load three products', () => {

    expect(component.products.length).toBe(3);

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

    component.onAddToCart(component.products[0]);

    expect(component.cartCount).toBe(1);

  });

  it('should initialize page message', () => {

    expect(component.pageMessage)
      .toBe('Products loaded successfully.');

  });

});
