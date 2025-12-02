import { Component, Input } from '@angular/core';
import { Router } from '@angular/router';

/**
 * Microservislerde ve farklı Angular projelerinde kolayca kullanılabilen standart navbar componenti.
 * Kullanıcı adı ve logout fonksiyonu parent tarafından sağlanabilir.
 */
@Component({
  selector: 'shared-navbar',
  templateUrl: './shared-navbar.component.html',
  styleUrls: ['./shared-navbar.component.css'],
  standalone: true
})
export class SharedNavbarComponent {
  @Input() username: string = '';
  @Input() logout: () => void = () => {};

  constructor(public router: Router) {}

  isActive(route: string): boolean {
    return this.router.url.includes(route);
  }
} 