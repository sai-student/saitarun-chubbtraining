import { Injectable, computed, effect, signal } from '@angular/core';
import { PRODUCTS, Product } from './data';

export interface CartItem { product: Product; qty: number; }

@Injectable({ providedIn: 'root' })
export class StoreService {
  readonly items = signal<CartItem[]>(this.load());
  readonly count = computed(() => this.items().reduce((n, i) => n + i.qty, 0));
  readonly total = computed(() => this.items().reduce((n, i) => n + i.qty * i.product.price, 0));

  constructor() {
    effect(() => localStorage.setItem('cart',
      JSON.stringify(this.items().map(i => [i.product.id, i.qty]))));
  }

  add(product: Product) {
    const found = this.items().find(i => i.product.id === product.id);
    if (found) this.setQty(product.id, found.qty + 1);
    else this.items.update(list => [...list, { product, qty: 1 }]);
  }

  setQty(id: number, qty: number) {
    this.items.update(list => list
      .map(i => i.product.id === id ? { ...i, qty } : i)
      .filter(i => i.qty > 0));
  }

  clear() { this.items.set([]); }

  private load(): CartItem[] {
    try {
      const saved: [number, number][] = JSON.parse(localStorage.getItem('cart') ?? '[]');
      return saved.flatMap(([id, qty]) => {
        const product = PRODUCTS.find(p => p.id === id);
        return product ? [{ product, qty }] : [];
      });
    } catch { return []; }
  }
}
