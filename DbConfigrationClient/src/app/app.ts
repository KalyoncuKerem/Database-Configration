import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SharedNavbarComponent } from './common/shared-navbar/shared-navbar.component';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, SharedNavbarComponent, HttpClientModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('River.DbConfigration.Client');

  username = 'admin';  // burada gerçek kullanıcı adını verebilirsin
  logout = () => {
    // oturum kapatma işlemini burada yap
    // ör: this.auth.signOut(); this.router.navigateByUrl('/login');
    console.log('logout!');
}
}