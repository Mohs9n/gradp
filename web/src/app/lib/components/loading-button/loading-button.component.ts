import { Component, input } from '@angular/core';

@Component({
  selector: 'app-loading-button',
  imports: [],
  templateUrl: './loading-button.component.html',
  styleUrl: './loading-button.component.css'
})
export class LoadingButtonComponent {
  loading = input<boolean>(false);
  styles = input<string>('');
  disabled = input<boolean>(false);
  dontSubmit = input<boolean>(false);
}
