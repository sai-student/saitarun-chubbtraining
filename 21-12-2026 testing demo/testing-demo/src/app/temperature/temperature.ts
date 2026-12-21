
import { Component } from '@angular/core';

@Component({
  selector: 'app-temperature',
  imports: [],
  templateUrl: './temperature.html',
  styleUrl: './temperature.css'
})
export class Temperature {

  temperature = 24;

  increase() {
    if (this.temperature < 30) {
      this.temperature++;
    }
  }

  decrease() {
    if (this.temperature > 16) {
      this.temperature--;
    }
  }

  reset() {
    this.temperature = 24;
  }
}
