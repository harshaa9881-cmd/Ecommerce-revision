import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { switchMap } from 'rxjs';

import { Product } from '../../models/product';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './product-details.html'
})
export class ProductDetails implements OnInit {
  private readonly cdr = inject(ChangeDetectorRef);
  private route = inject(ActivatedRoute);
  private productService = inject(ProductService);

  product: Product | null = null;
  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.route.paramMap.pipe(
      switchMap(params =>
        this.productService.getProductById(Number(params.get('id')))
      )
    ).subscribe({
      next: product => {
        this.product = product;
        this.cdr.detectChanges();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.status === 404
            ? 'Product not found.'
            : 'Unable to load product details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }
}
