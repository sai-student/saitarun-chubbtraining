
import { TestBed } from '@angular/core/testing';
import { Product } from './product';
import { Discount } from '../discount';
import { describe, it, expect, vi, beforeEach } from 'vitest';

describe('Product Component', () => {

  let component: Product;
  let fixture: any;
  let mockDiscountService: any;

  beforeEach(() => {

    mockDiscountService = {
      getDiscountPercentage: vi.fn().mockReturnValue(10)
    };

    TestBed.configureTestingModule({
      imports: [Product],
      providers: [
        {
          provide: Discount,
          useValue: mockDiscountService
        }
      ]
    });

    fixture = TestBed.createComponent(Product);
    component = fixture.componentInstance;

  });

  it('should be created', () => {
    expect(component).toBeTruthy();
  });

  it('should calculate final price with 10% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(10);

    component.calculateFinalPrice();

    expect(component.finalPrice()).toBe(1800);
  });

  it('should calculate final price with 25% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(25);

    component.calculateFinalPrice();

    expect(component.finalPrice()).toBe(1500);
  });

  it('should calculate final price with 0% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(0);

    component.calculateFinalPrice();

    expect(component.finalPrice()).toBe(2000);
  });

  it('should calculate final price with 50% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(50);

    component.calculateFinalPrice();

    expect(component.finalPrice()).toBe(1000);
  });

  it('should calculate final price with 100% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(100);

    component.calculateFinalPrice();

    expect(component.finalPrice()).toBe(0);
  });

});
