import { Component, inject, input } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { Product } from './data';
import { StoreService } from './store.service';

@Component({
  selector: 'app-product-card',
  imports: [DecimalPipe],
  template: `
    <div class="pic"><img [src]="product().image" [alt]="product().name"></div>
    <h3>{{ product().name }}</h3>
    <p>⭐ {{ product().rating }} / 5</p>
    <p class="price">₹{{ product().price | number }}</p>
    <button class="btn" (click)="store.add(product())">Add to cart</button>`,
  styles: `:host{display:block;background:#fff;padding:16px;border-radius:4px} h3{font-size:16px;min-height:38px}`,
})
export class ProductCardComponent {
  product = input.required<Product>();
  store = inject(StoreService);
}