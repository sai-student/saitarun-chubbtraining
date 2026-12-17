//change font and colour

// import { Directive, signal } from '@angular/core';

// @Directive({
//   selector: '[changefont]',
//   host: {
//     '(mouseenter)': 'isHovered.set(true)',
//     '(mouseleave)': 'isHovered.set(false)',

//     '[style.fontFamily]': 'isHovered() ? "Georgia" : "Arial"',
//     '[style.color]': 'isHovered() ? "blue" : "black"'
//   }
// })
// export class Changefont {

//   isHovered = signal(false);

// }

//chnage font size
import { Directive, signal } from '@angular/core';

@Directive({
  selector: '[changefont]',
  host: {
    '(mouseenter)': 'isHovered.set(true)',
    '(mouseleave)': 'isHovered.set(false)',

    '[style.fontSize]': 'isHovered() ? "25px" : "16px"',
    // '[style.fontFamily]': 'isHovered() ? "Georgia" : "Arial"',
    // '[style.color]': 'isHovered() ? "blue" : "black"'
  }
})
export class Changefont {
  isHovered = signal(false);
}