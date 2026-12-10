
export enum PaymentMethod {
  Card = 1,
  UPI = 2,
  NetBanking = 3,
  CashOnDelivery = 4
}

export enum PaymentStatus {
  Pending = 1,
  Successful = 2,
  Failed = 3,
  Refunded = 4
}

export enum OrderStatus {
  Pending = 1,
  Confirmed = 2,
  Shipped = 3,
  Delivered = 4,
  Cancelled = 5
}

export interface CheckoutRequest {
  addressLine: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  paymentMethod: PaymentMethod;
  simulatePaymentFailure?: boolean;
}

export interface OrderItem {
  orderItemId: number;
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
}

export interface Order {
  orderId: number;
  orderDate: string;
  totalAmount: number;
  orderStatus: OrderStatus;
  addressLine: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  paymentMethod: PaymentMethod;
  paymentStatus: PaymentStatus;
  items: OrderItem[];
}
