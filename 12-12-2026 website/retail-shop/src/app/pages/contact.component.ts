import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

@Component({
  imports: [FormsModule],
  template: `
    <section class="panel">
      <h1>Contact Us</h1>
      <p>Email: support&#64;shopykart.example<br>Phone: +91 00000 00000<br>Hours: Monday to Saturday, 9 am to 6 pm</p>
      @if (sentTo()) { <p role="status">✅ Thanks, {{ sentTo() }}. Your message has been sent.</p> }
      <form #f="ngForm" (ngSubmit)="submit(f)">
        <label>Name <input name="name" ngModel required #n="ngModel"></label>
        @if (n.invalid && n.touched) { <div class="err">Enter your name.</div> }
        <label>Email <input name="email" type="email" ngModel required email #e="ngModel"></label>
        @if (e.invalid && e.touched) { <div class="err">Enter a valid email address.</div> }
        <label>Message <textarea name="message" rows="5" ngModel required></textarea></label>
        <button class="btn" [disabled]="f.invalid">Send message</button>
      </form>
    </section>`,
  styles: `section{max-width:640px;margin:auto}`,
})
export class ContactComponent {
  sentTo = signal('');
  submit(f: NgForm) { this.sentTo.set(f.value.name); f.resetForm(); }
}
