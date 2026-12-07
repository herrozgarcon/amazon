export interface Product {
  productId: number;
  categoryId: number;
  name: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  imageUrl: string | null;
}

export interface CreateProductRequest {
  categoryId: number;
  name: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  imageUrl: string | null;
}

export interface UpdateProductRequest {
  categoryId: number;
  name: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  imageUrl: string | null;
}
