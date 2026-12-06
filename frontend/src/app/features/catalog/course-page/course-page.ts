import { Component, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-course-page',
  imports: [MatCardModule],
  templateUrl: './course-page.html',
})
export class CoursePage {
  readonly id = input<string>(); // route parameter :id
  // TODO: inject the services you need and build the page.
}
