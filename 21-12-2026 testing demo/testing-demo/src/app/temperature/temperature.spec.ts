
import { TestBed } from '@angular/core/testing';
import { Temperature } from './temperature';

describe('Temperature', () => {

  let component: Temperature;
  let fixture: any;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Temperature]
    }).compileComponents();

    fixture = TestBed.createComponent(Temperature);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should be created', () => {
    expect(component).toBeTruthy();
  });

  it('should have initial temperature as 24', () => {
    expect(component.temperature).toBe(24);
  });

  it('should increase temperature to 25', () => {
    component.increase();
    expect(component.temperature).toBe(25);
  });

  it('should decrease temperature to 23', () => {
    component.decrease();
    expect(component.temperature).toBe(23);
  });

  it('should increase twice and reset temperature to 24', () => {
    component.increase();
    component.increase();
    component.reset();

    expect(component.temperature).toBe(24);
  });

  it('should not increase temperature beyond 30', () => {
    component.temperature = 30;
    component.increase();

    expect(component.temperature).toBe(30);
  });

  it('should not decrease temperature below 16', () => {
    component.temperature = 16;
    component.decrease();

    expect(component.temperature).toBe(16);
  });

  it('should display 25°C after clicking Increase button', () => {
    const button = fixture.nativeElement.querySelectorAll('button')[0];

    button.click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('h1').textContent.trim()).toBe('25°C');
  });

  it('should display 23°C after clicking Decrease button', () => {
    const button = fixture.nativeElement.querySelectorAll('button')[1];

    button.click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('h1').textContent.trim()).toBe('23°C');
  });

  it('should display 24°C after clicking Reset button', () => {
    component.increase();
    fixture.detectChanges();

    const button = fixture.nativeElement.querySelectorAll('button')[2];

    button.click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('h1').textContent.trim()).toBe('24°C');
  });

});
