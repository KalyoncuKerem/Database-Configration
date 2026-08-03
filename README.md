# 🌐 Database Configuration System / Veritabanı Konfigürasyon Sistemi

> **Language / Dil**: [Türkçe](#-türkçe) | [English](#-english)

---

<a name="-türkçe"></a>
## 🇹🇷 Türkçe

### 📋 Proje Hakkında
**Database Configuration System** (Veritabanı Konfigürasyon Sistemi), veritabanı bağlantı dizelerini (Connection String) güvenli bir şekilde oluşturmak, önizlemek, şifrelemek (encrypt) ve yönetmek amacıyla geliştirilmiş full-stack bir web uygulamasıdır.

Projeye ait frontend (istemci) **Angular 20** ile geliştirilmiş olup, backend tarafı **.NET Web API** mimarisi üzerine kurulmuştur.

### ✨ Öne Çıkan Özellikler
- **Bağlantı Dizesi Oluşturma**: Sunucu adı (Server Name), veritabanı (Catalog), kullanıcı adı (IdPart), parola (Password), zaman aşımı (Connection Timeout), MARS (Multiple Active Result Sets) ve Güvenilir Bağlantı (Trusted Connection) parametreleri ile özelleştirilebilir connection string üretimi.
- **Şifreleme & Önizleme**: Bağlantı dizelerini kaydetmeden önce anlık şifrelenmiş (encrypted) halini önizleme imkanı.
- **Güvenli Kayıt**: Oluşturulan veritabanı konfigürasyonlarını şifrelenmiş değerleriyle birlikte veritabanına saklama.
- **Tek Tıkla Kopyalama**: Üretilen şifreli metni panoya (clipboard) doğrudan kopyalama.
- **Modern ve Duyarlı Arayüz**: Angular Material, PrimeNG ve Bootstrap bileşenleri ile tasarlanmış kullanıcı dostu arayüz.

### 🛠️ Teknolojiler ve Kütüphaneler

#### Frontend (`DbConfigrationClient`)
- **Framework**: Angular 20 (Standalone Components, Signals, RxJS)
- **UI Kütüphaneleri**: Angular Material, PrimeNG, PrimeIcons, Bootstrap 5
- **Dil**: TypeScript, HTML5, SCSS / CSS3

#### Backend (`DbConfigrationBackend`)
- **Framework**: .NET Web API / C#
- **Test**: River.UnitTests (XUnit / NUnit)

---

### 📁 Proje Yapısı

```text
Database-Configration-main/
├── DbConfigrationBackend/        # .NET Web API Arka Plan Servisleri & Birim Testleri
│   └── River.UnitTests/         # Test Projesi
└── DbConfigrationClient/         # Angular İstemci Uygulaması
    ├── src/
    │   ├── app/
    │   │   ├── common/          # Ortak Bileşenler (Shared Navbar vb.)
    │   │   ├── pages/           # Sayfalar (Home, Secondary vb.)
    │   │   └── services/        # API Servisleri (ConStringService)
    │   └── assets/              # Marka ve Logo Görselleri
    └── package.json
```

---

### 🚀 Kurulum ve Çalıştırma

#### Ön Gereksinimler
- **Node.js**: v18.x veya üzeri
- **npm**: v9.x veya üzeri
- **Angular CLI**: v20.x (`npm install -g @angular/cli`)
- **.NET SDK**: 8.0 / 9.0 veya üzeri

#### 1. Backend (Arka Plan Servisi)
```bash
cd DbConfigrationBackend
dotnet restore
dotnet run
```
Backend servisi varsayılan olarak `https://localhost:7210/` adresinde çalışır.

#### 2. Frontend (İstemci Uygulaması)
```bash
cd DbConfigrationClient
npm install
npm start
# veya
ng serve
```
Tarayıcınızda `http://localhost:4200/` adresine giderek uygulamayı kullanabilirsiniz.

---

### 📡 API Uç Noktaları (Endpoints)

| Yöntem | Uç Nokta | Açıklama |
| :--- | :--- | :--- |
| `POST` | `/api/ConString/CreateConString` | Yeni konfigürasyon kaydeder ve şifreli değeri döner. |
| `POST` | `/api/ConString/PreviewConstring` | Bağlantı dizesini kaydetmeden şifrelenmiş haliyle önizler. |
| `GET`  | `/api/ConString/GetAllConStrings` | Tüm veritabanı konfigürasyonlarını listeler. |
| `GET`  | `/api/ConString/GetConStringById/{id}` | ID değerine göre özel konfigürasyon getirir. |

---

<br/>
<br/>

<a name="-english"></a>
## 🇬🇧 English

### 📋 About The Project
**Database Configuration System** is a full-stack web application designed to generate, preview, encrypt, and manage database connection strings securely.

The frontend client is powered by **Angular 20**, while the backend service is built on **.NET Web API** architecture.

### ✨ Key Features
- **Connection String Builder**: Flexible connection string generator supporting Server Name, Database Catalog, User ID, Password, Connection Timeout, MARS (Multiple Active Result Sets), and Trusted Connection options.
- **Real-Time Encryption & Preview**: Instantly preview the encrypted connection string before persisting it.
- **Secure Persistence**: Save database configuration items with their generated encrypted strings.
- **One-Click Copy**: Copy generated encrypted strings directly to the clipboard.
- **Modern & Responsive UI**: Built with Angular Material, PrimeNG, and Bootstrap 5 components for an intuitive user experience.

### 🛠️ Tech Stack & Dependencies

#### Frontend (`DbConfigrationClient`)
- **Framework**: Angular 20 (Standalone Components, Signals, RxJS)
- **UI Libraries**: Angular Material, PrimeNG, PrimeIcons, Bootstrap 5
- **Language**: TypeScript, HTML5, SCSS / CSS3

#### Backend (`DbConfigrationBackend`)
- **Framework**: .NET Web API / C#
- **Testing**: River.UnitTests

---

### 📁 Repository Structure

```text
Database-Configration-main/
├── DbConfigrationBackend/        # .NET Web API Backend & Unit Tests
│   └── River.UnitTests/         # Backend Test Suite
└── DbConfigrationClient/         # Angular Frontend Application
    ├── src/
    │   ├── app/
    │   │   ├── common/          # Shared Components (Navbar, etc.)
    │   │   ├── pages/           # Views (Home, Secondary, etc.)
    │   │   └── services/        # Services (ConStringService)
    │   └── assets/              # Logos and Static Assets
    └── package.json
```

---

### 🚀 Getting Started

#### Prerequisites
- **Node.js**: v18.x or higher
- **npm**: v9.x or higher
- **Angular CLI**: v20.x (`npm install -g @angular/cli`)
- **.NET SDK**: 8.0 / 9.0 or higher

#### 1. Backend Setup
```bash
cd DbConfigrationBackend
dotnet restore
dotnet run
```
The backend API service runs by default at `https://localhost:7210/`.

#### 2. Frontend Setup
```bash
cd DbConfigrationClient
npm install
npm start
# or
ng serve
```
Open `http://localhost:4200/` in your web browser.

---

### 📡 API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `POST` | `/api/ConString/CreateConString` | Saves a new configuration and returns the encrypted string. |
| `POST` | `/api/ConString/PreviewConstring` | Previews the encrypted connection string without saving to DB. |
| `GET`  | `/api/ConString/GetAllConStrings` | Retrieves all stored connection configurations. |
| `GET`  | `/api/ConString/GetConStringById/{id}` | Fetches a specific configuration by ID. |
