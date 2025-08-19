import { AsyncPipe, DOCUMENT } from '@angular/common';
import { Component, HostBinding, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { Observable } from 'rxjs';
import { BasicUserInfo } from '../../../lib/types/auth.types';
import { AuthService } from '../../../lib/services/auth.service';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faBrain } from '@fortawesome/free-solid-svg-icons';


@Component({
  selector: 'app-navbar',
  imports: [RouterLink, RouterLinkActive, AsyncPipe, FontAwesomeModule],
  templateUrl: './navbar.component.html'
})
export class NavbarComponent {

  faBrain = faBrain;

  private readonly authService = inject(AuthService);
  user$: Observable<BasicUserInfo | null> = this.authService.user$;
  
  logout() {
    this.authService.logout();
  }

  // theme controller
  light = 'nord';
  dark = 'night';

  // @HostBinding('class') className = '';
  // currentTheme: string = 'dark';
  currentTheme: string = this.dark;

  document = inject(DOCUMENT);

  ngOnInit(): void {
    this.setInitialTheme();
  }

  setInitialTheme(): void {
    const storedTheme = localStorage.getItem('theme');
    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
    let themeToSet = this.light; // Your default theme

    if (storedTheme) {
      themeToSet = storedTheme;
    } else if (prefersDark) {
      const prefersDarkTheme = this.getPrefersDarkThemeFromConfig();
      themeToSet = prefersDarkTheme || this.dark; // Fallback if not found
    }

    this.currentTheme = themeToSet; // Set the initial currentTheme
    this.setTheme(themeToSet);

    // Update the checkbox state based on the initial theme
    const checkbox = this.document.querySelector('.theme-controller') as HTMLInputElement;
    if (checkbox) {
      checkbox.checked = themeToSet === (this.getPrefersDarkThemeFromConfig() || this.dark);
    }
  }

  toggleTheme(event: Event): void {
    const isDark = (event.target as HTMLInputElement).checked;
    const theme = isDark ? (this.getPrefersDarkThemeFromConfig() || this.dark) : this.light;
    this.currentTheme = theme; // Update currentTheme on toggle
    this.setTheme(theme);
    localStorage.setItem('theme', theme);
  }

  // setTheme(themeName: string): void {
  //   // this.className = themeName;
  //   const isDark = themeName === this.dark;

  //   this.document.documentElement.setAttribute('data-theme', themeName);
  // }


  setTheme(themeName: string): void {
    // this.className = themeName;
    const isDark = themeName === this.dark;
    if (isDark) {
      this.document.documentElement.setAttribute('data-theme', 'dark');
    } else {
      // this.document.documentElement.removeAttribute('data-theme');
      this.document.documentElement.setAttribute('data-theme', themeName);
    }
  }

  getPrefersDarkThemeFromConfig(): string | undefined {
    return this.dark;
  }
}
