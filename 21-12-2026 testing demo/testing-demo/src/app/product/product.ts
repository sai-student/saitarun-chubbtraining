
import { Component, inject, signal } from '@angular/core';
import { Discount } from '../discount';

@Component({
  selector: 'app-product',
  imports: [],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product {

  discountService = inject(Discount);

  productPrice = 2000;

  finalPrice = signal(0);

  calculateFinalPrice() {

    const discount = this.discountService.getDiscountPercentage();

    const result = this.productPrice -
      (this.productPrice * discount / 100);

    this.finalPrice.set(result);

  }

}
