import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

interface Course {
  id: number;
  name: string;
  category: string;
  duration: string;
  fee: string;
}

@Component({
  selector: 'app-course-list',
  imports: [RouterLink],
  templateUrl: './course-list.html',
  styleUrl: './course-list.css'
})
export class CourseList {

  route = inject(ActivatedRoute);

  selectedCategory = signal('All');

  courses: Course[] = [
    {
      id: 101,
      name: 'Angular Fundamentals',
      category: 'Development',
      duration: '40 hours',
      fee: '₹5,000'
    },
    {
      id: 102,
      name: 'Azure Fundamentals',
      category: 'Cloud',
      duration: '24 hours',
      fee: '₹4,000'
    },
    {
      id: 103,
      name: 'Python Programming',
      category: 'Development',
      duration: '30 hours',
      fee: '₹3,500'
    },
    {
      id: 104,
      name: 'AWS Fundamentals',
      category: 'Cloud',
      duration: '25 hours',
      fee: '₹4,500'
    },
    {
      id: 105,
      name: 'SQL Fundamentals',
      category: 'Database',
      duration: '20 hours',
      fee: '₹3,000'
    },
    {
      id: 106,
      name: 'MongoDB',
      category: 'Database',
      duration: '15 hours',
      fee: '₹2,500'
    }
  ];

  filteredCourses = signal<Course[]>(this.courses);

  constructor() {

    this.route.paramMap.subscribe(params => {

      const category = params.get('category') ?? 'All';

      this.selectedCategory.set(
        category === 'All'
          ? 'All'
          : category.charAt(0).toUpperCase() + category.slice(1)
      );

      if (category === 'All') {

        this.filteredCourses.set(this.courses);

      } else {

        this.filteredCourses.set(
          this.courses.filter(course =>
            course.category.toLowerCase() === category.toLowerCase()
          )
        );

      }

    });
    

  }
  selectedCourse = signal<Course | null>(null);

viewDetails(course: Course) {
  this.selectedCourse.set(course);
}

}