import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { StoreService } from '../store.service';

@Component({
  imports: [DecimalPipe, FormsModule, RouterLink],
  template: `
    <section class="panel">
      @if (orderId()) {
        <h1>✅ ORDER PLACED SUCCESSFULLY</h1>
        <p>Order number: {{ orderId() }}</p>
        <a class="btn" routerLink="/">Continue shopping</a>
      } @else if (store.count()) {
        <h1>Payment</h1>
        <p>This is a mock payment. Don’t enter real card details.</p>
        <p class="price">Total: ₹{{ store.total() | number }}</p>
        <form #f="ngForm" (ngSubmit)="pay()">
          <label>Delivery address <textarea name="address" ngModel required></textarea></label>
          <label>Name on card <input name="card" ngModel required></label>
          <label>Card number (16 digits) <input name="number" ngModel required pattern="[0-9]{16}" placeholder="1111222233334444"></label>
          <label>Expiry (MM/YY) <input name="expiry" ngModel required pattern="(0[1-9]|1[0-2])/[0-9]{2}"></label>
          <label>CVV <input name="cvv" type="password" ngModel required pattern="[0-9]{3}"></label>
          <button class="btn" [disabled]="f.invalid || busy()">{{ busy() ? 'Processing…' : 'Pay now' }}</button>
        </form>
      } @else { <p>Your cart is empty. <a routerLink="/products">Browse products</a></p> }
    </section>`,
  styles: `section{max-width:560px;margin:auto}`,
})
export class PaymentComponent {
  store = inject(StoreService);
  busy = signal(false);
  orderId = signal('');
  pay() {
    this.busy.set(true);
    setTimeout(() => {
      this.orderId.set('SK' + Date.now().toString().slice(-8));
      this.store.clear();
    }, 1200);
  }
}
