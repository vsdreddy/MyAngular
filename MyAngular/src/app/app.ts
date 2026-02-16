import { Component } from '@angular/core';
import { HeaderComponent } from './header/header.component';
import { LeftNavigationComponent } from './left-navigation/left-navigation.component';
import { BodyComponent } from './body/body.component';

@Component({
  selector: 'app-root',
  imports: [HeaderComponent, LeftNavigationComponent, BodyComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
