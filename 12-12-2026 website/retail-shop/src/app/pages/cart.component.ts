import { Component, inject } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { StoreService } from '../store.service';

@Component({
  imports: [DecimalPipe, RouterLink],
  template: `
    <section class="panel">
      <h1>Shopping Cart</h1>
      @for (i of store.items(); track i.product.id) {
        <div class="row">
          <img [src]="i.product.image" [alt]="i.product.name">
          <strong>{{ i.product.name }}</strong>
          <span>
            <button (click)="store.setQty(i.product.id, i.qty - 1)" aria-label="Decrease quantity">−</button>
            {{ i.qty }}
            <button (click)="store.setQty(i.product.id, i.qty + 1)" aria-label="Increase quantity">+</button>
          </span>
          <span>₹{{ i.product.price * i.qty | number }}</span>
          <button (click)="store.setQty(i.product.id, 0)">Remove</button>
        </div>
      } @empty { <p>Your cart is empty. <a routerLink="/products">Browse products</a></p> }
      @if (store.count()) {
        <p class="price">Subtotal: ₹{{ store.total() | number }}</p>
        <a class="btn" routerLink="/payment">Proceed to payment</a>
      }
    </section>`,
  styles: `.row{display:flex;flex-wrap:wrap;gap:16px;align-items:center;padding:12px 0;border-bottom:1px solid #ddd} strong{flex:1;min-width:160px} img{width:60px;height:60px;object-fit:contain}`,
})
export class CartComponent { store = inject(StoreService); }