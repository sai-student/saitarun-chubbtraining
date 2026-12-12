import { Component, computed, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CATEGORIES, PRODUCTS } from '../data';
import { ProductCardComponent } from '../product-card.component';

@Component({
  imports: [RouterLink, ProductCardComponent],
  template: `
    <div class="layout">
      <aside class="panel">
        <h3>Category</h3>
        <a routerLink="/products" [queryParams]="{cat: null}" queryParamsHandling="merge">All</a>
        @for (c of categories; track c) {
          <a routerLink="/products" [queryParams]="{cat: c}" queryParamsHandling="merge" [class.on]="c === cat()">{{ c }}</a>
        }
        <h3>Customer rating</h3>
        <label><input type="checkbox" (change)="fourPlus.set(!fourPlus())"> 4 stars and up</label>
        <h3>Sort by</h3>
        <select aria-label="Sort by" (change)="sort.set($any($event.target).value)">
          <option value="">Featured</option>
          <option value="low">Price: low to high</option>
          <option value="high">Price: high to low</option>
        </select>
      </aside>
      <section>
        <p>{{ results().length }} results @if (q()) { for “{{ q() }}” }</p>
        <div class="grid">
          @for (p of results(); track p.id) { <app-product-card [product]="p" /> }
          @empty { <p>No products match. Try another search or filter.</p> }
        </div>
      </section>
    </div>`,
  styles: `.layout{display:grid;grid-template-columns:220px 1fr;gap:16px;align-items:start}
    aside a{display:block;padding:4px 0} aside a.on{font-weight:bold} input[type=checkbox]{width:auto}
    @media(max-width:650px){.layout{grid-template-columns:1fr}}`,
})
export class ProductsComponent {
  q = input<string>();
  cat = input<string>();
  fourPlus = signal(false);
  sort = signal('');
  categories = CATEGORIES;
  results = computed(() => {
    const term = (this.q() ?? '').toLowerCase();
    const list = PRODUCTS.filter(p =>
      `${p.name} ${p.category}`.toLowerCase().includes(term) &&
      (!this.cat() || p.category === this.cat()) &&
      (!this.fourPlus() || p.rating >= 4));
    const dir = this.sort() === 'low' ? 1 : this.sort() === 'high' ? -1 : 0;
    return list.sort((a, b) => dir * (a.price - b.price));
  });
}
