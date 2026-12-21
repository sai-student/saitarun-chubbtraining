
import { Component, inject } from '@angular/core';
import { Store } from '@ngrx/store';
import { AsyncPipe } from '@angular/common';

import {
  addBook,
  borrowBook,
  resetBooks
} from '../library.actions';

@Component({
  selector: 'app-library',
  imports: [AsyncPipe],
  templateUrl: './library.html',
  styleUrl: './library.css'
})
export class Library {

  store = inject(Store<{ books: number }>);

  books$ = this.store.select(state => state.books);

  addBook() {
    this.store.dispatch(addBook());
  }

  borrowBook() {
    this.store.dispatch(borrowBook());
  }

  resetBooks() {
    this.store.dispatch(resetBooks());
  }

}
