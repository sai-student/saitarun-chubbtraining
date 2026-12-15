
// import { Component, signal } from '@angular/core';
// import { interval, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-countdown-timer',
//   imports: [],
//   templateUrl: './countdown-timer.html',
//   styleUrl: './countdown-timer.css'
// })
// export class CountdownTimer {

//   initialTime = 10;

//   // Signal to store remaining time
//   timeLeft = signal(this.initialTime);

//   timerSubscription?: Subscription;

//   status = signal('Ready to start');

//   startTimer() {

//     if (this.timerSubscription && !this.timerSubscription.closed) {
//       return;
//     }

//     if (this.timeLeft() === 0) {
//       return;
//     }

//     this.status.set('Timer is running');

//     this.timerSubscription = interval(1000).subscribe(() => {

//       this.timeLeft.update(value => value - 1);

//       if (this.timeLeft() === 0) {

//         this.timerSubscription?.unsubscribe();
//         this.timerSubscription = undefined;

//         this.status.set('Time is up!');

//       }

//     });

//   }

//   stopTimer() {

//     this.timerSubscription?.unsubscribe();

//     this.timerSubscription = undefined;

//     if (this.timeLeft() > 0) {
//       this.status.set('Timer stopped');
//     }

//   }

//   resetTimer() {

//     this.stopTimer();

//     this.timeLeft.set(this.initialTime);

//     this.status.set('Ready to start');

//   }

//   formatTime(): string {

//     const minutes = Math.floor(this.timeLeft() / 60);

//     const seconds = this.timeLeft() % 60;

//     return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;

//   }

// }


