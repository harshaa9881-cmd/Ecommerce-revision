
export interface CartItem {
  cartItemId: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  subtotal: number;
}

export interface Cart {
  cartId: number | null;
  customerId: number;
  items: CartItem[];
  totalQuantity: number;
  totalAmount: number;
}
