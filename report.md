# Test Raporu — ECommerceApp

**Öğrenci:** Efe Düzçay  
**Numara:** 20230108057  
**Framework:** NUnit 3 / .NET 8  
**Toplam Test:** 13 | **Geçti:** 6 | **Başarısız:** 7

---

## Kasıtlı Hatalar

| ID | Dosya | Metot | Hata |
|----|-------|-------|------|
| B1 | Cart.cs | AddItem() | Aynı ürün eklenince miktar artmıyor, yeni satır açılıyor |
| B2 | Cart.cs | GetTotal() | `int / int` bölümü yüzünden indirim hesabı her zaman 0 çıkıyor |
| B3 | Cart.cs | RemoveItem() | Olmayan ürün silinmek istenince exception fırlatılmıyor |
| B4 | OrderService.cs | PlaceOrder() | Boş sepet ile sipariş verilince hata üretilmiyor |
| B5 | OrderService.cs | ProcessPayment() | Negatif ödeme tutarı kabul ediliyor |

---

## Test Sonuçları

| TC | Test | Tür | Sonuç | Neden |
|----|------|-----|-------|-------|
| TC-01 | AddItem_SameProduct_ShouldIncrementQuantity | Unit | FAIL | B1: ItemCount=2 oldu, 1 bekleniyordu |
| TC-02 | GetTotal_WithDiscount_ShouldCalculateCorrectly | Unit | FAIL | B2: 100₺ beklendi 90₺, int bölümü yüzünden indirim uygulanmadı |
| TC-03 | RemoveItem_NonExistent_ShouldThrowException | Unit | FAIL | B3: Exception gelmedi, metot sessizce döndü |
| TC-04 | AddItem_ValidProduct_ShouldIncreaseItemCount | Unit | PASS | — |
| TC-05 | GetTotal_EmptyCart_ShouldReturnZero | Unit | PASS | — |
| TC-06 | AddItem_ValidProduct_ItemCountIsOne | Black Box | PASS | — |
| TC-07 | AddItem_NegativePriceProduct_ShouldThrowException | Black Box | FAIL | Negatif fiyat validasyonu yok, ürün eklendi |
| TC-08 | GetTotal_TwoProductsAt50_ReturnsWith100 | Black Box | PASS | — |
| TC-09 | PlaceOrder_InternalStatusField_ShouldBePlaced | Gray Box | PASS | — |
| TC-10 | GetTotal_InternalDiscountedTotal_ShouldReflect10PercentDiscount | Gray Box | FAIL | B2: _discountedTotal=3000 geldi, 2700 bekleniyordu |
| TC-11 | FullFlow_AddProductPlaceOrderProcessPayment_ShouldSucceed | Integration | PASS | — |
| TC-12 | PlaceOrder_EmptyCart_ShouldThrowInvalidOperationException | Integration | FAIL | B4: Exception fırlatılmadı, sipariş "başarılı" döndü |
| TC-13 | ProcessPayment_NegativeAmount_ShouldThrowArgumentException | Integration | FAIL | B5: -100₺ kabul edildi |

---

## Fail Eden Testlerin Analizi

**TC-01 / B1 — AddItem duplicate sorunu**

```csharp
// Hatalı:
_items.Add(new CartItem(product, quantity)); // her seferinde yeni satır

// Doğrusu:
var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
if (existing != null) { existing.Quantity += quantity; return; }
_items.Add(new CartItem(product, quantity));
```

**TC-02 & TC-10 / B2 — int bölümü hatası**

```csharp
// Hatalı:
decimal discountFactor = 1 - discountPercent / 100; // 10/100 = 0

// Doğrusu:
decimal discountFactor = 1 - (decimal)discountPercent / 100m;
```

**TC-03 / B3 — RemoveItem sessiz hata**

```csharp
// Hatalı: item null ise hiçbir şey yapmıyor

// Doğrusu:
if (item == null)
    throw new ArgumentException($"Product {productId} not in cart.");
```

**TC-07 — Negatif fiyat validasyonu eksik**

```csharp
// Cart.AddItem() içine eklenecek:
if (product.Price < 0)
    throw new ArgumentException("Product price cannot be negative.");
```

**TC-12 / B4 — Boş sepet kontrolü eksik**

```csharp
// PlaceOrder() içine eklenecek:
if (cart.IsEmpty)
    throw new InvalidOperationException("Cannot place order with empty cart.");
```

**TC-13 / B5 — Negatif tutar kontrolü eksik**

```csharp
// ProcessPayment() içine eklenecek:
if (amount <= 0)
    throw new ArgumentException("Payment amount must be positive.");
```

---

## Özet

| Test Türü | Toplam | Geçti | Başarısız |
|-----------|--------|-------|-----------|
| Unit (White Box) | 5 | 2 | 3 |
| Black Box | 3 | 2 | 1 |
| Gray Box | 2 | 1 | 1 |
| Integration | 3 | 1 | 2 |
| **Toplam** | **13** | **6** | **7** |

7 başarısız testin tamamı kasıtlıdır ve yukarıda belirtilen bug'lardan kaynaklanmaktadır.
