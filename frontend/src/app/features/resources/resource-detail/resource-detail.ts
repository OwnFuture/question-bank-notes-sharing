import { Component, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-resource-detail',
  imports: [MatCardModule],
  templateUrl: './resource-detail.html',
})
export class ResourceDetailPage {
  readonly id = input<string>(); // route parameter :id
  // TODO: inject the services you need and build the page.
}
