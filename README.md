# 🛡️ .NET Core Identity & Redis Role Management Panel

Bu proje; kullanıcı kimlik doğrulama (Authentication), yetkilendirme (Authorization), rol yönetimi ve Redis tabanlı dağıtık önbellekleme (Distributed Caching) mekanizmalarını içeren modern bir web uygulamasıdır.

## 🚀 Öne Çıkan Özellikler

* **Identity Sistemi:** Kayıt olma, giriş yapma, hesap kilitleme (Lockout) ve çerez tabanlı oturum yönetimi.
* **Rol Yönetimi:** Admin paneli üzerinden dinamik rol oluşturma, silme ve kullanıcılara çoklu rol atama işlemleri.
* **Redis Entegrasyonu:** `IDistributedCache` kullanılarak veritabanı yükünü hafifleten ve performansı artıran önbellekleme mimarisi.
* **Güvenlik:** Yalnızca `Admin` yetkisine sahip kullanıcıların erişebildiği korumalı sayfalar.

## 🛠️ Kullanılan Teknolojiler

* ASP.NET Core MVC (C#)
* Entity Framework Core (Code First)
* MS SQL Server (LocalDB)
* Redis (StackExchange.Redis)
* Bootstrap & Bootstrap Icons

## ⚙️ Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

### 1. Ön Gereksinimler
* Bilgisayarınızda [.NET SDK](https://dotnet.microsoft.com/download) yüklü olmalıdır.
* **SQL Server** (LocalDB sürümü yeterlidir) çalışıyor olmalıdır.
* **Redis** sunucusu yerelde **`localhost:1453`** portunda çalışıyor olmalıdır. *(Farklı bir port kullanıyorsanız `Program.cs` içinden güncelleyebilirsiniz).*

### 2. Projeyi İndirin
Terminali açın ve projeyi bilgisayarınıza klonlayın:
```bash
git clone https://github.com/beraercvk-maker/Identity-Redis-Panel.git
cd Identity-Redis-Panel/Identity
