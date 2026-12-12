export interface Product { id: number; name: string; category: string; price: number; rating: number; image: string; }

const p = (id: number, name: string, category: string, price: number, rating: number, image: string): Product =>
  ({ id, name, category, price, rating, image });

const img = (path: string) => `https://cdn.dummyjson.com/product-images/${path}/thumbnail.webp`;
const book = (isbn: string) => `https://covers.openlibrary.org/b/isbn/${isbn}-L.jpg`;

export const PRODUCTS: Product[] = [
  p(1, 'Samsung Galaxy S10', 'Electronics', 15999, 4.3, img('smartphones/samsung-galaxy-s10')),
  p(2, 'Apple AirPods Max Silver', 'Electronics', 59900, 4.1, img('mobile-accessories/apple-airpods-max-silver')),
  p(3, 'Apple MacBook Pro 14"', 'Electronics', 169900, 4.5, img('laptops/apple-macbook-pro-14-inch-space-grey')),
  p(4, 'Apple Watch Series 4 Gold', 'Electronics', 24999, 3.9, img('mobile-accessories/apple-watch-series-4-gold')),
  p(5, 'Gigabyte Aorus Men’s T-Shirt', 'Fashion', 999, 4.0, img('mens-shirts/gigabyte-aorus-men-tshirt')),
  p(6, 'Puma Future Rider Trainers', 'Fashion', 6999, 4.4, img('mens-shoes/puma-future-rider-trainers')),
  p(7, 'Prada Women’s Bag', 'Fashion', 89999, 4.2, img('womens-bags/prada-women-bag')),
  p(8, 'Frying Pan', 'Home', 899, 4.1, img('kitchen-accessories/pan')),
  p(9, 'Table Lamp', 'Home', 749, 3.8, img('home-decoration/table-lamp')),
  p(10, 'Knoll Saarinen Conference Chair', 'Home', 42999, 4.3, img('furniture/knoll-saarinen-executive-conference-chair')),
  p(11, 'To Kill a Mockingbird', 'Books', 399, 4.6, book('9780061120084')),
  p(12, 'Pride and Prejudice', 'Books', 299, 4.7, book('9780141439518')),
];
export const CATEGORIES = [...new Set(PRODUCTS.map(x => x.category))];