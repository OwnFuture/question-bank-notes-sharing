import { Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';

/** A reusable card for one resource in a list (home, course page, search). TODO: add an input and the template. */
@Component({
  selector: 'app-resource-card',
  imports: [MatCardModule],
  template: `<mat-card><mat-card-content class="muted">TODO: resource card</mat-card-content></mat-card>`,
})
export class ResourceCard {}
