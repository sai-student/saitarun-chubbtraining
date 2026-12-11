
import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-employee',
  imports: [],
  templateUrl: './employee.html',
  styleUrl: './employee.css'
})
export class Employee {

  marks = input<any>({
    mathematics: 75,
    science: 80,
    english: 85
  });

  marksChange = output<any>();

  increase(subject: string) {
    const updatedMarks = { ...this.marks() };

    if (updatedMarks[subject] < 100) {
      updatedMarks[subject]++;
      this.marksChange.emit(updatedMarks);
    }
  }

  decrease(subject: string) {
    const updatedMarks = { ...this.marks() };

    if (updatedMarks[subject] > 0) {
      updatedMarks[subject]--;
      this.marksChange.emit(updatedMarks);
    }
  }

  resetMarks() {
    this.marksChange.emit({
      mathematics: 75,
      science: 80,
      english: 85
    });
  }
}
