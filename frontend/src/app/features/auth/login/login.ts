import { Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-login',
  imports: [MatCardModule, MatIconModule],
  styleUrl: '../auth.scss',
  templateUrl: './login.html',
})
export class Login {
  // TODO: inject the services you need and build the page.
}
