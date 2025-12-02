# Shared Navbar Component

Bu klasördeki `shared-navbar` componenti, microservis ve farklı Angular projelerinde kolayca kullanılmak üzere tasarlanmıştır.

## Kullanım

1. **Kopyalama:**
   - `shared-navbar.component.ts`, `shared-navbar.component.html`, `shared-navbar.component.css` dosyalarını ve bu klasörü istediğiniz Angular projesinin uygun bir yerine kopyalayın.

2. **Import:**
   - Componenti standalone olarak import edebilirsiniz:
     ```typescript
     import { SharedNavbarComponent } from '.../shared-navbar/shared-navbar.component';
     ```

3. **Template'te Kullanım:**
   ```html
   <shared-navbar [username]="kullaniciAdi" [logout]="logoutFonksiyonu"></shared-navbar>
   ```
   - `username`: Kullanıcı adını string olarak verin.
   - `logout`: Çıkış fonksiyonunu parent componentten verin.

4. **Rotalar ve Menü:**
   - Menü başlıklarını ve rotaları kendi projenize göre component içinde güncelleyebilirsiniz.

## Notlar
- Bootstrap ve FontAwesome/Bootstrap Icons gibi bağımlılıklar projenizde yüklü olmalıdır.
- Logo dosyasını (`/assets/river-logo.svg`) projenizin assets klasörüne eklemeyi unutmayın.

---
Herhangi bir Angular projesine kolayca entegre edilebilir. 