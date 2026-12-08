import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Product } from '../../models/product';
import { ProductCard } from '../../components/product-card/product-card';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [FormsModule, ProductCard],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {

  products: Product[] = [
    {
      productId: 1,
      productName: 'Laptop',
      description: 'High performance laptop',
      price: 55000,
      stockQuantity: 10
    },
    {
      productId: 2,
      productName: 'Smartphone',
      description: 'Latest smartphone',
      price: 25000,
      stockQuantity: 15
    },
    {
      productId: 3,
      productName: 'Headphones',
      description: 'Wireless headphones',
      price: 2500,
      stockQuantity: 0
    }
  ];

  searchText = '';

  cartCount = 0;

  pageMessage = '';

  ngOnInit(): void {
    this.pageMessage = 'Products loaded successfully.';
  }

  get filteredProducts(): Product[] {
    return this.products.filter(product =>
      product.productName
        .toLowerCase()
        .includes(this.searchText.toLowerCase())
    );
  }

  onAddToCart(product: Product): void {
    this.cartCount++;

    console.log(product.productName + ' added to cart');
  }

}
