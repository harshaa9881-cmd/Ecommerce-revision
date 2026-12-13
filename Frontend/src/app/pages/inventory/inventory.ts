import {
  Component,
  computed,
  inject,
  OnInit,
  signal
} from '@angular/core';

import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Product } from '../../models/product';
import { ProductUpdate } from '../../models/product';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [FormsModule, CurrencyPipe],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css'
})
export class Inventory implements OnInit {

  private productService = inject(ProductService);

  products = signal<Product[]>([]);
  isLoading = signal(false);
  isSaving = signal<number | null>(null);

  errorMessage = signal('');
  successMessage = signal('');

  stockChanges = signal<Record<number, number>>({});

  readonly lowStockThreshold = 5;

  totalProducts = computed(() => this.products().length);

  lowStockCount = computed(() =>
    this.products().filter(
      product =>
        product.stockQuantity > 0 &&
        product.stockQuantity <= this.lowStockThreshold
    ).length
  );

  outOfStockCount = computed(() =>
    this.products().filter(
      product => product.stockQuantity === 0
    ).length
  );

  totalAvailableStock = computed(() =>
    this.products().reduce(
      (total, product) => total + product.stockQuantity,
      0
    )
  );

  ngOnInit(): void {
    this.loadInventory();
  }

  loadInventory(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.productService.getAllProducts().subscribe({
      next: products => {
        this.products.set(products);
        this.stockChanges.set({});

        this.isLoading.set(false);
      },
      error: error => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.isLoading.set(false);
      }
    });
  }

  onStockChange(productId: number, value: number): void {
    const quantity = Number(value);

    if (!Number.isInteger(quantity) || quantity < 0) {
      return;
    }

    this.stockChanges.update(changes => ({
      ...changes,
      [productId]: quantity
    }));

    this.successMessage.set('');
    this.errorMessage.set('');
  }

  getStockValue(product: Product): number {
    return this.stockChanges()[product.productId]
      ?? product.stockQuantity;
  }

  getStockStatus(quantity: number): string {
    if (quantity === 0) {
      return 'Out of Stock';
    }

    if (quantity <= this.lowStockThreshold) {
      return 'Low Stock';
    }

    return 'In Stock';
  }

  getStockClass(quantity: number): string {
    if (quantity === 0) {
      return 'bg-danger';
    }

    if (quantity <= this.lowStockThreshold) {
      return 'bg-warning text-dark';
    }

    return 'bg-success';
  }

  saveStock(product: Product): void {
    const newQuantity = this.getStockValue(product);

    if (!Number.isInteger(newQuantity) || newQuantity < 0) {
      this.errorMessage.set('Stock quantity must be a non-negative whole number.');
      return;
    }

    if (newQuantity === product.stockQuantity) {
      this.errorMessage.set('Enter a different stock quantity before saving.');
      return;
    }

    const update: ProductUpdate = {
      productName: product.productName,
      description: product.description,
      price: product.price,
      stockQuantity: newQuantity,
      categoryId: product.categoryId,
      isActive: product.isActive
    };

    this.isSaving.set(product.productId);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.productService.updateProduct(
      product.productId,
      update
    ).subscribe({
      next: () => {
        this.products.update(products =>
          products.map(item =>
            item.productId === product.productId
              ? { ...item, stockQuantity: newQuantity }
              : item
          )
        );

        this.stockChanges.update(changes => {
          const updated = { ...changes };
          delete updated[product.productId];
          return updated;
        });

        this.successMessage.set(
          `Stock updated successfully for ${product.productName}.`
        );

        this.isSaving.set(null);
      },
      error: error => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.isSaving.set(null);
      }
    });
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.message
        ?? 'Unable to complete the inventory operation. Please try again.';
    }

    return 'An unexpected error occurred.';
  }
}
