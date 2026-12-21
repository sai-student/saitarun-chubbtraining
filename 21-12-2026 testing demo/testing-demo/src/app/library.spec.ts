
import { TestBed } from '@angular/core/testing';
import { Library } from './library';

describe('Library', () => {
  let service: Library;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Library);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return initial book count as 50', () => {
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should add 10 books', () => {
    service.addBooks(10);
    expect(service.getAvailableBooks()).toBe(60);
  });

  it('should borrow 5 books', () => {
    service.borrowBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should reject borrowing 60 books', () => {
    service.borrowBooks(60);
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should borrow 10 books and return 5 books', () => {
    service.borrowBooks(10);
    service.returnBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should return true for 20 available books', () => {
    expect(service.isAvailable(20)).toBe(true);
  });

  it('should return false for 100 books', () => {
    expect(service.isAvailable(100)).toBe(false);
  });

  it('should reject negative book quantity', () => {
    service.addBooks(-10);
    expect(service.getAvailableBooks()).toBe(50);
  });
});
