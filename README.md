# ECommerceApp — C# Test Projesi

**Öğrenci:** Efe Düzçay | **Numara:** 20230108057

Bu proje, yazılım test yöntemlerini uygulamalı olarak göstermek amacıyla geliştirilmiştir. Basit bir e-ticaret sistemi üzerinde kasıtlı hatalar bırakılmış ve bu hatalar farklı test teknikleriyle yakalanmıştır.

## Proje Yapısı

```
ECommerceApp/
 ├── Core/
 │    ├── Product.cs
 │    ├── Cart.cs           ← Bug B1, B2, B3
 │    └── OrderService.cs   ← Bug B4, B5
 ├── Program.cs
 └── ECommerceApp.csproj

ECommerceApp.Tests/
 ├── UnitTests/
 │    └── CartUnitTests.cs
 ├── BlackBoxTests/
 │    └── CartBlackBoxTests.cs
 ├── GrayBoxTests/
 │    └── OrderGrayBoxTests.cs
 ├── IntegrationTests/
 │    └── OrderIntegrationTests.cs
 └── ECommerceApp.Tests.csproj
```

## Kullanılan Teknolojiler

- .NET 8
- NUnit 3
- NUnit3TestAdapter

## Kasıtlı Hatalar

| Hata | Dosya | Açıklama |
|------|-------|----------|
| B1 | Cart.cs | Aynı ürün iki kez eklenince adet artmıyor, duplicate satır oluşuyor |
| B2 | Cart.cs | İndirim hesabında `int / int` bölümü kullanıldığı için sonuç hep 0 |
| B3 | Cart.cs | Sepette olmayan ürün silinmek istenince exception fırlatılmıyor |
| B4 | OrderService.cs | Boş sepet ile sipariş verilince hata fırlatılmıyor |
| B5 | OrderService.cs | Negatif ödeme tutarı kabul ediliyor |

## Test Türleri

**White Box (Unit Test):** Kodun iç yapısı bilinerek yazıldı. `Cart` sınıfının metodları direkt test edildi.

**Black Box Test:** Kaynak koda bakılmadan, sadece girdi-çıktı ilişkisine göre yazıldı.

**Gray Box Test:** Reflection kullanılarak private alanlar kontrol edildi. Hem dış davranış hem iç durum doğrulandı.

**Integration Test:** Ürün ekleme, sipariş verme ve ödeme adımları birlikte test edildi.

## Çalıştırma

```bash
# Derleme
dotnet build

# Testleri çalıştır
dotnet test

# Konsol uygulaması
dotnet run --project ECommerceApp
```

## Test Sonuçları

```
Toplam test sayısı: 13
Geçti:             6
Başarısız:         7
```

7 test kasıtlı olarak fail edecek şekilde tasarlanmıştır. Her fail eden test bir bug'ı yakalamaktadır. Detaylı açıklamalar için `report.md` dosyasına bakınız.
