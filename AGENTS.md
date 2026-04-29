# Easy Cash — Proje Mimarisi

## Genel Bakış

**Easy Cash**, ASP.NET Core 8.0 ile geliştirilmiş web tabanlı bir dijital bankacılık / para transfer uygulamasıdır. Kullanıcı kimlik doğrulama, hesap yönetimi, hesaplar arası para transferi, döviz kuru takibi ve fatura ödeme modüllerini kapsar.

---

## Teknoloji Yığını

| Katman | Teknoloji |
|--------|-----------|
| Web Framework | ASP.NET Core 8.0 (C#) |
| Şablon Motoru | Razor Views |
| ORM | Entity Framework Core 8.0.19 |
| Veritabanı | SQL Server (SQLEXPRESS — `EasyCashDb`) |
| Kimlik Doğrulama | ASP.NET Core Identity (özel `AppUser / AppRole`) |
| Doğrulama | FluentValidation 12.0.0 |
| E-posta | MailKit 4.13.0 + NETCore.MailKit 2.1.0 |
| Ön Yüz | Bootstrap + jQuery + Gentella Admin Şablonu |

---

## Mimari Desen: 5 Katmanlı N-Tier MVC

```
┌──────────────────────────────────────────────────────────────┐
│             Presentation (ASP.NET Core MVC)                  │
│     Controllers / Views / ViewComponents / ViewModels        │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│              Business Logic Layer (BLL)                      │
│       Service arayüzleri, Manager'lar, Validator'lar         │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│                   DTO Layer                                  │
│          Request / Response transfer nesneleri               │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│         Data Access Layer (Repository Pattern)               │
│   DAL arayüzleri, EF implementasyonları, DbContext           │
└──────────────────────┬───────────────────────────────────────┘
                       │
┌──────────────────────▼───────────────────────────────────────┐
│                  Entity Layer                                │
│             Domain / veritabanı model sınıfları              │
└──────────────────────┬───────────────────────────────────────┘
                       │
                  SQL Server
```

---

## Proje Klasör Yapısı

```
Easy-Cash-main/
├── EasyCashİdentityProjectEntityLayer/         # Domain modeller
│   └── Concrete/
│       ├── AppUser.cs
│       ├── AppRole.cs
│       ├── CustomerAccount.cs
│       ├── CustomerAccountProcess.cs
│       └── ElectricBill.cs
│
├── EasyCashİdentityProjectDataAccessLayer/     # Veri erişim
│   ├── Abstract/                              # DAL arayüzleri
│   │   ├── IGenericDal.cs
│   │   ├── ICustomerAccountDal.cs
│   │   └── ICustomerAccountProcessDal.cs
│   ├── Concrete/
│   │   └── Context.cs                         # IdentityDbContext<AppUser, AppRole, int>
│   ├── EntityFramework/                       # EF implementasyonları
│   │   ├── EfCustomerAccountDal.cs
│   │   └── EfCustomerAccountProcessDal.cs
│   ├── Repositories/
│   │   └── GenericRepository.cs               # Generic CRUD base
│   └── Migrations/                            # 10 migration dosyası
│
├── EasyCashİdentityProjectBusinessLayer/       # İş mantığı
│   ├── Abstract/                              # Service arayüzleri
│   │   ├── IGenericService.cs
│   │   ├── ICustomerAccountService.cs
│   │   └── ICustomerAccountProcessService.cs
│   ├── Concrete/
│   │   ├── CustomerAccountManager.cs
│   │   ├── CustomerAccountProcessManager.cs
│   │   └── CurrencyHelper.cs                  # TCMB döviz XML çekici
│   └── ValidationRules/
│       └── AppUserValidationRules/
│           └── AppUserRegisterValidator.cs    # FluentValidation kuralları
│
├── EasyCashİdentityProjectDtoLayer/            # Transfer nesneleri
│   └── Dtos/
│       ├── AppUserDtos/
│       │   ├── AppUserRegisterDto.cs
│       │   └── AppUserEditDto.cs
│       └── CustomerAccountProcessDtos/
│           └── SendMonyForCustomerAccountProcessDto.cs
│
└── EasyCashİdentityProjectPresentation/        # Web uygulaması
    ├── Controllers/                           # 11 controller
    ├── Models/                                # ViewModels + CustomIdentityValidator
    ├── Views/                                 # Razor şablonları
    ├── ViewComponents/                        # Layout partial'ları
    ├── wwwroot/                               # Statik dosyalar (Gentella admin)
    └── Program.cs                             # DI kayıtları, middleware
```

---

## Entity (Domain) Modeller

### AppUser : IdentityUser\<int\>
Identity'yi genişletir. Ek alanlar:
- `Name`, `Surname`
- `District`, `City`
- `ImageUrl`
- `ConfirmCode` — 6 haneli e-posta doğrulama kodu
- Navigation: `List<CustomerAccount> CustomerAccounts`

### CustomerAccount
| Alan | Tip | Açıklama |
|------|-----|----------|
| `CustomerAccountId` | int (PK) | |
| `CustomerAccountNumber` | string | Hesap numarası |
| `CustomerAccountCurrency` | string | Para birimi ("Türk Lirası", "USD", …) |
| `CustomerAccountBalance` | decimal | Bakiye |
| `BankBranch` | string | Şube adı |
| `AppUserId` | int (FK) | Hesap sahibi |

Navigation: `CustomerSender` (giden işlemler), `CustomerReceiver` (gelen işlemler)

### CustomerAccountProcess
| Alan | Tip | Açıklama |
|------|-----|----------|
| `CustomerAccountProcessId` | int (PK) | |
| `ProcessType` | string | "Havale", vb. |
| `Amount` | decimal | İşlem tutarı |
| `ProcessDate` | DateTime | İşlem tarihi |
| `SenderID` | int? (FK) | Gönderen hesap |
| `ReceiverID` | int? (FK) | Alıcı hesap |
| `Description` | string? | Açıklama |

### ElectricBill
- `ContractNumber`, `CustomerName`, `BillingPeriod`, `PaymentDueDate`, `Amount`, `IsPaid`
- Fatura ödeme modülü için ayrılmış; henüz işlem akışına entegre edilmemiş.

---

## Veritabanı İlişkileri (EF Fluent API — Context.cs)

```
AppUser          ──(1:N)──> CustomerAccount
CustomerAccount  ──(1:N)──> CustomerAccountProcess  (SenderCustomer)
CustomerAccount  ──(1:N)──> CustomerAccountProcess  (ReceiverCustomer)
```

- Cascade delete yalnızca `AppUser → CustomerAccount` ilişkisinde aktif.
- `CustomerAccountProcess`'ten hesaplara doğru cascade **kapalı** (veri bütünlüğü).

---

## Kimlik Doğrulama Akışı

```
1. Kayıt (RegisterController)
   ├─ AppUserRegisterDto alınır, FluentValidation doğrular
   ├─ UserManager ile kullanıcı oluşturulur
   ├─ 6 haneli ConfirmCode üretilir (random.Next(100000, 999999))
   ├─ Gmail SMTP üzerinden doğrulama maili gönderilir
   └─ TempData["email"] ile ConfirmMailController'a yönlendirilir

2. E-posta Doğrulama (ConfirmMailController)
   ├─ Kullanıcı kodu girer
   ├─ AppUser.ConfirmCode ile karşılaştırılır
   ├─ Eşleşirse EmailConfirmed = true
   └─ Login sayfasına yönlendirilir

3. Giriş (LoginController)
   ├─ SignInManager.PasswordSignInAsync() çağrılır
   ├─ EmailConfirmed == false ise giriş reddedilir
   └─ Başarılı girişte MyAccountsController'a yönlendirilir
```

**Şifre kuralları (CustomIdentityValidator):**  
Min 6 karakter, en az 1 büyük harf, 1 küçük harf, 1 rakam, 1 özel karakter.

---

## Controller Tablosu

| Controller | GET | POST | Auth | Amaç |
|-----------|-----|------|------|------|
| `LoginController` | ✓ | ✓ | Hayır | Giriş formu / kimlik doğrulama |
| `RegisterController` | ✓ | ✓ | Hayır | Kayıt / e-posta gönderme |
| `ConfirmMailController` | ✓ | ✓ | Hayır | Kod doğrulama |
| `MyAccountsController` | ✓ | ✓ | `[Authorize]` | Profil görüntüleme / güncelleme |
| `MyLastProcessController` | ✓ | — | `[Authorize]` | İşlem geçmişi |
| `SendMoneyController` | ✓ | ✓ | `[Authorize]` | Para transferi |
| `AccountListForCopyController` | ✓ | — | `[Authorize]` | Hesap listesi |
| `ExchangeController` | ✓ | — | `[Authorize]` | Döviz kurları |
| `ElectricBillController` | ✓ | ✓ | `[Authorize]` | Fatura ödeme (stub) |
| `CustomerLayoutController` | ✓ | — | `[Authorize]` | Layout view |
| `HomeController` | ✓ | — | Hayır | Anasayfa / hata |

Varsayılan rota: `{controller=Login}/{action=Index}/{id?}`

---

## Dependency Injection (Program.cs)

```csharp
// DAL
builder.Services.AddScoped<ICustomerAccountDal, EfCustomerAccountDal>();
builder.Services.AddScoped<ICustomerAccountProcessDal, EfCustomerAccountProcessDal>();

// BLL
builder.Services.AddScoped<ICustomerAccountService, CustomerAccountManager>();
builder.Services.AddScoped<ICustomerAccountProcessService, CustomerAccountProcessManager>();

// Identity
builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<Context>()
    .AddErrorDescriber<CustomIdentityValidator>();
```

---

## Temel Özellikler ve Veri Akışları

### Para Transferi (SendMoneyController)
1. Kullanıcının "Türk Lirası" hesapları listelenir (SelectList).
2. Alıcı hesap numarası ve tutar girilir.
3. `SendMonyForCustomerAccountProcessDto` ile `CustomerAccountProcess` kaydı oluşturulur.
4. ProcessType = `"Havale"`, ProcessDate = bugün, SenderID / ReceiverID set edilir.

> **Eksik:** Bakiye güncellenmemekte; yetersiz bakiye kontrolü yok; atomik transaction kullanılmıyor.

### Döviz Kurları (ExchangeController + CurrencyHelper)
- TCMB XML API'si (`https://www.tcmb.gov.tr/kurlar/today.xml`) asenkron olarak çekilir.
- USD, EUR, GBP alış/satış değerleri parse edilir.
- ViewBag ile view'a aktarılır.

### İşlem Geçmişi (MyLastProcessController)
- Kullanıcının TL hesabı `ICustomerAccountService` ile bulunur.
- `ICustomerAccountProcessService.MyLastProcess(accountId)` çağrılır.
- EF `Include()` ile `SenderCustomer.AppUser` ve `ReceiverCustomer.AppUser` eager-load edilir.

---

## Bilinen Sorunlar ve Teknik Borç

| # | Sorun | Konum | Önem |
|---|-------|-------|------|
| 1 | **Hardcoded e-posta şifresi** | `RegisterController.cs:64` | Kritik |
| 2 | **Hardcoded bağlantı dizesi** | `Context.cs:16` | Kritik |
| 3 | **Transfer bakiye güncellenmiyor** | `SendMoneyController.cs` | Yüksek |
| 4 | **Atomik transaction yok** | `SendMoneyController.cs` | Yüksek |
| 5 | **"Deneme" controller yönlendirmesi** | `SendMoneyController.cs` | Yüksek |
| 6 | **ElectricBill POST boş** | `ElectricBillController.cs` | Orta |
| 7 | **Her istekte yeni DbContext** | `GenericRepository.cs`, birkaç controller | Orta |
| 8 | **FluentValidation MinimumLength hatası** | `AppUserRegisterValidator.cs:21` | Orta |
| 9 | **Varsayılan şehir/ilçe hardcoded** | `RegisterController.cs:41-43` | Düşük |
| 10 | **Test projesi yok** | — | Düşük |

---

## Migration Geçmişi

| Migration | Tarih | İçerik |
|-----------|-------|--------|
| `first_mig` | 2025-08-05 | İlk şema |
| `mig_edit-identity` | 2025-08-05 | Identity tablo düzenlemeleri |
| `mig_add_appuser_approle_tables` | 2025-08-05 | Identity tabloları |
| `mig_add_relation_customerAccount_appUser` | 2025-08-05 | AppUser FK |
| `mid_add_confirm_code` | 2025-08-06 | ConfirmCode kolonu |
| `mig_add_customer_relation_process` | 2025-08-11 | Process ilişkileri |
| `add_amount` | 2025-08-11 | Amount kolonu |
| `mig_CustomerAccountProcess_add_description` | 2025-08-11 | Description kolonu |
| `addDescription` | 2025-08-12 | Ek description düzeltmesi |
| `addNewColumnDFixed` | 2025-08-13 | Kolon düzeltmeleri |
