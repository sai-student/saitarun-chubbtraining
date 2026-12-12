import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { StoreService } from './store.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header>
      <a class="logo" routerLink="/">ShopKart</a>
      <nav>
        <a routerLink="/" routerLinkActive="on" [routerLinkActiveOptions]="{exact:true}">Home</a>
        <a routerLink="/products" routerLinkActive="on">Products</a>
        <a routerLink="/about" routerLinkActive="on">About Us</a>
        <a routerLink="/contact" routerLinkActive="on">Contact Us</a>
      </nav>
      <div class="search">
        <input #box placeholder="Search products" aria-label="Search products" (keyup.enter)="search(box.value)">
        <button (click)="search(box.value)" aria-label="Search">🔍</button>
      </div>
      <a routerLink="/cart">🛒 Cart ({{ store.count() }})</a>
    </header>
    <main><router-outlet /></main>
    <footer>ShopKart, a demo store. No real orders or payments.</footer>`,
  styles: `
    header{display:flex;flex-wrap:wrap;gap:20px;align-items:center;padding:12px 20px;background:#131921}
    header a{color:#fff} .logo{font-size:24px;font-weight:bold} nav{display:flex;flex-wrap:wrap;gap:16px}
    nav a.on{border-bottom:2px solid #febd69}
    .search{display:flex;flex:1;min-width:220px} .search input{border:0;border-radius:4px 0 0 4px}
    .search button{background:#febd69;border:0;padding:0 16px;border-radius:0 4px 4px 0;cursor:pointer}
    footer{background:#232f3e;color:#fff;text-align:center;padding:24px}`,
})
export class AppComponent {
  store = inject(StoreService);
  private router = inject(Router);
  search(q: string) { this.router.navigate(['/products'], { queryParams: { q: q.trim() || null } }); }
}
