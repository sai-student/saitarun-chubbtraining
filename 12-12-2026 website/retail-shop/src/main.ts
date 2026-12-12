import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter, withComponentInputBinding, withInMemoryScrolling, Routes } from '@angular/router';
import { AppComponent } from './app/app.component';
import { HomeComponent } from './app/pages/home.component';
import { ProductsComponent } from './app/pages/products.component';
import { AboutComponent } from './app/pages/about.component';
import { ContactComponent } from './app/pages/contact.component';
import { CartComponent } from './app/pages/cart.component';
import { PaymentComponent } from './app/pages/payment.component';

const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'products', component: ProductsComponent },
  { path: 'about', component: AboutComponent },
  { path: 'contact', component: ContactComponent },
  { path: 'cart', component: CartComponent },
  { path: 'payment', component: PaymentComponent },
  { path: '**', redirectTo: '' },
];

bootstrapApplication(AppComponent, {
  providers: [provideRouter(routes, withComponentInputBinding(),
    withInMemoryScrolling({ scrollPositionRestoration: 'top' }))],
}).catch(console.error);
