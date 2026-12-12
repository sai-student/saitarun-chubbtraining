import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CATEGORIES, PRODUCTS } from '../data';
import { ProductCardComponent } from '../product-card.component';

@Component({
  imports: [RouterLink, ProductCardComponent],
  template: `
    <section class="hero">
      <h1>The Big Year-End Sale</h1>
      <p>Phones, fashion, home and books in one place.</p>
      <a class="btn" routerLink="/products">Shop now</a>
    </section>
    <div class="grid">
      @for (c of categories; track c.name) {
        <a class="panel" routerLink="/products" [queryParams]="{cat: c.name}">
          <h2>{{ c.name }}</h2><div class="pic"><img [src]="c.image" [alt]="c.name"></div><p>See all</p>
        </a>
      }
    </div>
    <h2>Top rated</h2>
    <div class="grid">
      @for (p of top; track p.id) { <app-product-card [product]="p" /> }
    </div>`,
  styles: `.hero{background:linear-gradient(120deg,#232f3e,#37798a);color:#fff;padding:56px 32px;margin-bottom:16px;border-radius:4px} h1{font-size:36px;margin:0}`,
})
export class HomeComponent {
  categories = CATEGORIES.map(name => ({ name, image: PRODUCTS.find(p => p.category === name)!.image }));
  top = [...PRODUCTS].sort((a, b) => b.rating - a.rating).slice(0, 4);
}
