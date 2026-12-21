
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Library {

  private availableBooks = 50;

  getAvailableBooks(): number {
    return this.availableBooks;
  }

  addBooks(quantity: number): void {
    if (Number.isInteger(quantity) && quantity > 0) {
      this.availableBooks += quantity;
    }
  }

  borrowBooks(quantity: number): void {
    if (
      Number.isInteger(quantity) &&
      quantity > 0 &&
      this.availableBooks >= quantity
    ) {
      this.availableBooks -= quantity;
    }
  }

  returnBooks(quantity: number): void {
    if (Number.isInteger(quantity) && quantity > 0) {
      this.availableBooks += quantity;
    }
  }

  isAvailable(quantity: number): boolean {
    return Number.isInteger(quantity) &&
      quantity >= 0 &&
      this.availableBooks >= quantity;
  }
}
