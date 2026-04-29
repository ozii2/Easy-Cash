# Easy Cash — Claude Code Talimatları

## MİMARİ KURAL: 5 Katmanlı N-Tier Yapısı Korunmalıdır

Bu proje **kesinlikle** aşağıdaki 5 katmanlı yapıyı korur. Hiçbir değişiklik bu yapıyı bozamaz:

```
EntityLayer → DataAccessLayer → BusinessLayer → DtoLayer → Presentation
```

### Katman Sorumlulukları

| Katman | Proje | Sorumluluk |
|--------|-------|------------|
| Entity | `EasyCashİdentityProjectEntityLayer` | Yalnızca domain model sınıfları. Başka hiçbir mantık girmez. |
| DAL | `EasyCashİdentityProjectDataAccessLayer` | Yalnızca veri erişimi. `IGenericDal` + EF implementasyonları. |
| BLL | `EasyCashİdentityProjectBusinessLayer` | Yalnızca iş mantığı. `IGenericService` + Manager'lar + Validator'lar. |
| DTO | `EasyCashİdentityProjectDtoLayer` | Yalnızca veri transfer nesneleri. Mantık içermez. |
| Presentation | `EasyCashİdentityProjectPresentation` | Yalnızca Controller / View / ViewModel. |

### Yasak Değişiklikler

- Controller içine doğrudan EF/DbContext kodu yazılmaz.
- Entity sınıflarına iş mantığı metodu eklenmez.
- DAL katmanı BLL'yi referans alamaz (bağımlılık yönü yukarıdan aşağıya doğrudur).
- BLL katmanı Presentation'ı referans alamaz.
- DTO nesneleri Entity nesnelerini miras alamaz / extend edemez.
- Yeni bir özellik eklenirken tüm katmanlara uygun dosyalar oluşturulmalıdır (Interface → Implementation → DTO → Controller sırası).

### Dependency Injection Kuralı

Her servis/repository `Program.cs` içinde `AddScoped<Interface, Implementation>()` ile kayıt edilir. Doğrudan `new` ile somutlaştırma yapılmaz (mevcut `GenericRepository` içindeki `new Context()` örneği teknik borçtur, yeni kodda tekrar edilmez).

### Bağımlılık Yönü (ok yönünde referans verilir)

```
Presentation → BLL (Interface üzerinden)
Presentation → DTO
BLL          → DAL (Interface üzerinden)
BLL          → Entity
DAL          → Entity
DTO          → (hiçbir katmanı referans almaz)
Entity       → (hiçbir katmanı referans almaz)
```

---

Mimari hakkında daha fazla detay için `AGENTS.md` dosyasına bakınız.
