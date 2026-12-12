export interface Product {
  id: number;
  name: string;
  price: number;
  description: string;
  brand: string;
  stock: number;
}

export const PRODUCTS: Product[] = [
  {
    id: 101,
    name: 'Laptop',
    price: 55000,
    description: 'High performance laptop for programming and gaming.',
    brand: 'HP',
    stock: 10
  },
  {
    id: 102,
    name: 'Smartphone',
    price: 25000,
    description: 'Smartphone with excellent camera and battery.',
    brand: 'Samsung',
    stock: 15
  },
  {
    id: 103,
    name: 'Monitor',
    price: 12000,
    description: 'Full HD monitor for work and entertainment.',
    brand: 'Dell',
    stock: 20
  },
  {
    id: 104,
    name: 'Keyboard',
    price: 1500,
    description: 'Mechanical keyboard with comfortable typing.',
    brand: 'Logitech',
    stock: 30
  },
  {
    id: 105,
    name: 'Mouse',
    price: 800,
    description: 'Wireless mouse with ergonomic design.',
    brand: 'Logitech',
    stock: 40
  }
];