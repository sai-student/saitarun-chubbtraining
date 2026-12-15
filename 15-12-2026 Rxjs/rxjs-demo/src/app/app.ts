import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { RxjsDemo } from './rxjs-demo/rxjs-demo';

// import { CountdownTimer } from './countdown-timer/countdown-timer';


@Component({
  imports: [RouterOutlet,RxjsDemo],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('rxjs-demo');
}
