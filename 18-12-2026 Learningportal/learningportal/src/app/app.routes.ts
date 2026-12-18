import { Routes } from '@angular/router';

import { Home } from './home/home';

import { Courses } from './courses/courses';

import { CourseList } from './courses/course-list';

import { Dashboard } from './dashboard/dashboard';

import { Profile } from './dashboard/profile/profile';

import { Progress } from './dashboard/progress/progress';

import { Login } from './login/login';

import { authGuard } from './guards/auth.guard';

export const routes: Routes = [

  {
    path: '',
    component: Home
  },

  {
    path: 'courses',
    component: Courses,

    children: [

      {
        path: '',
        component: CourseList
      },

      {
        path: ':category',
        component: CourseList
      }

    ]
  },

  {
    path: 'dashboard',
    component: Dashboard,

    canActivate: [authGuard],

    children: [

      {
        path: '',
        redirectTo: 'profile',
        pathMatch: 'full'
      },

      {
        path: 'profile',
        component: Profile
      },

      {
        path: 'progress',
        component: Progress
      }

    ]
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: '**',
    redirectTo: ''
  }

];