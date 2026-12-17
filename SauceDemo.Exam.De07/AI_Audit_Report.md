# BÁO CÁO THẨM ĐỊNH AI (Câu 5 / Y7) — ĐỀ 07: Kiểm thử Tính toán Tổng tiền & Thuế 8% tại Checkout Overview

- **Nhóm:** Nhóm Đề 07 (`SauceDemo.Exam.De07`)
- **Thành viên phụ trách chính (M4):** Thành viên 4 (AI Audit, Git PR, CI/CD & Docs)
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator, nghiệp vụ và assertion đều phải đối chiếu trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Bạn là QA Automation Engineer sử dụng C# (.NET 8), NUnit 4 và Selenium WebDriver 4 theo mô hình Page Object Model (POM).
Hãy đề xuất bộ test case kiểm thử chức năng "Tính toán Tổng tiền (Item total), Thuế (Tax) và Tổng thanh toán (Total) tại trang Checkout Overview" trên trang web https://www.saucedemo.com/ (tài khoản standard_user / secret_sauce).
Yêu cầu:
- Bao gồm các ca kiểm thử tích cực (happy path), biên (boundary) và các trường hợp liên quan đến thay đổi giỏ hàng / tính thuế / làm tròn số thập phân.
- Trình bày dưới dạng bảng gồm: Tên test case, Tiền điều kiện, Các bước thực hiện, Kết quả kỳ vọng.
- Không dùng Thread.Sleep, chỉ dùng WebDriverWait.
```

---

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)
> *(Thẩm định trực tiếp trên trang thật `https://www.saucedemo.com/` — ghi rõ lý do loại/sửa cho 5 ca)*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1 | Kiểm tra `Item total`, `Tax` (8%) và `Total` với 1 sản phẩm (`sauce-labs-backpack`) | **GIỮ** | Đúng nghiệp vụ cốt lõi của Đề 07; xác minh trực tiếp được trên `/checkout-step-two.html` (`$29.99`, Tax `$2.40`, Total `$32.39`). |
| 2 | Kiểm tra tính tổng và thuế 8% với tổ hợp nhiều sản phẩm (2, 3, 4, 6 sản phẩm) bằng kiểu `decimal` | **GIỮ** | Đảm bảo công thức cộng dồn nhiều sản phẩm không sai lệch dấu phẩy động (`double`/`float`) và đúng với mọi tổ hợp trên trang thật. |
| 3 | Kiểm tra làm tròn thuế 8% tại các mốc biên thập phân (sản phẩm rẻ nhất `$7.99` -> Tax `$0.64`, sản phẩm đắt nhất `$49.99` -> Tax `$4.00`) | **GIỮ** | Xác minh quy tắc làm tròn `Math.Round(itemTotal * 0.08m, 2, MidpointRounding.AwayFromZero)` khớp hiển thị thực tế của SauceDemo. |
| 4 | Kiểm tra áp dụng mã giảm giá (Promo/Coupon Code) trước khi tính thuế 8% | **SỬA** | **Sửa thành:** *Kiểm tra xóa bớt sản phẩm tại trang Cart trước khi vào Checkout Overview có cập nhật lại `Item total`, `Tax` và `Total` đúng không.* **Lý do:** Trên `saucedemo.com` thực tế **không có** ô nhập mã giảm giá/coupon ở cả `/cart.html` lẫn `/checkout-step-one.html`. |
| 5 | Kiểm tra thuế mặc định 10% theo khu vực giao hàng (Shipping Region) | **SỬA** | **Sửa thành:** *Kiểm tra mức thuế cố định 8% trên `Item total` tại Checkout Overview.* **Lý do:** SauceDemo không có chức năng chọn bang/khu vực và không áp mức thuế 10%; mức thuế thực tế cố định là **8%**. |
| 6 | Kiểm tra phí vận chuyển (Shipping Fee) được cộng thêm vào `Total` | **BỎ** | Trên trang thật `/checkout-step-two.html`, mục `Shipping Information` chỉ hiển thị text tĩnh `Free Pony Express Delivery!`, hoàn toàn không có dòng phí ship cộng vào `Total`. |
| 7 | Kiểm tra thay đổi phương thức thanh toán (COD / Credit Card / PayPal) làm thay đổi tổng thanh toán | **BỎ** | SauceDemo chỉ hiển thị thông tin tĩnh `Payment Information: SauceCard #31337`, không có dropdown hay lựa chọn phương thức thanh toán. |
| 8 | Kiểm tra chỉnh sửa số lượng (`Quantity > 1`) trực tiếp trên trang Checkout Overview | **BỎ** | Trên trang thật, `cart_quantity` chỉ là nhãn text tĩnh giá trị `1`, không có nút `+`/`-` hay ô nhập số lượng ở Cart và Checkout Overview. |

---

## 3. Biên bản Bắt lỗi AI (đối chiếu `Tests/AI_Generated_Draft.cs`)

| STT | Loại lỗi | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|----------|-----------------------|--------------------------------------------------------|------------------|
| 1 | **`Thread.Sleep` (Chờ cứng)** | `Thread.Sleep(1500);` | Chờ cứng làm chậm test và dễ gây flaky test nếu trang `/checkout-step-two.html` tải chậm hơn 1.5s trên CI. | Xóa `Thread.Sleep(1500)`, dùng `WebDriverWait` thông qua `BasePage` và `overviewPage.IsLoaded()`. |
| 2 | **Locator bịa** | `driver.FindElement(By.CssSelector("[data-test='tax-amount']")).Text;` | Kiểm tra DOM bằng DevTools trên `saucedemo.com/checkout-step-two.html`: thuộc tính `data-test="tax-amount"` **không tồn tại** (gây `NoSuchElementException`). Thuộc tính thật là `data-test="tax-label"` (class `summary_tax_label`). | Đưa locator thật `[data-test='tax-label']` vào `private readonly By _taxLabel` trong `CheckoutOverviewPage` và gọi `overviewPage.GetTax()`. |
| 3 | **Sai nghiệp vụ thuế & làm tròn** | `Math.Round(itemTotal * 0.10m, 2);` | AI tự suy đoán thuế **10%** (`0.10m`), trong khi trang thật SauceDemo tính thuế **8%** (`0.08m`). Ngoài ra `Math.Round(val, 2)` mặc định dùng `ToEven` (Banker's Rounding), có thể lệch ở mốc `.xx5` so với làm tròn `AwayFromZero`. | Sửa thành `Math.Round(expectedItemTotal * 0.08m, 2, MidpointRounding.AwayFromZero)`. |
| 4 | **Vi phạm POM, thiếu kiểm tra tổng & lỗi Culture khi parse tiền** | `driver.FindElement(...)` trong class Test; `decimal.Parse(taxText.Replace("Tax: $", ""))`; không kế thừa `BaseTest`, thiếu `[TestFixture]`/`[Test]`, không assert `Item total` và `Total` | Test gọi trực tiếp `IWebDriver`/`By`, không chạy được độc lập vì thiếu `[TestFixture]` và luồng login/checkout. `decimal.Parse` không truyền `CultureInfo.InvariantCulture` sẽ lỗi `FormatException` trên máy có locale dùng dấu `,` thập phân. | Cho `AI_Generated_PriceTaxDraft` kế thừa `BaseTest`, gắn `[TestFixture]` & `[Test]`, đi qua các Page Object (`LoginPage`, `InventoryPage`, `CartPage`, `CheckoutInfoPage`, `CheckoutOverviewPage`), dùng `ParseDollarAmount` (`CultureInfo.InvariantCulture`) và `Assert.Multiple` kiểm tra đủ `Item total`, `Tax`, `Total`. |

---

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong `Tests/AI_Generated_Draft.cs` (lưu ý: `Tests/LegacyPriceTaxTests.cs` sẽ được dọn ở Câu 2).
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (`data-test='subtotal-label'`, `data-test='tax-label'`, `data-test='total-label'`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, `Tests/AI_Generated_Draft.cs` không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (`Item total`, `Tax 8%` làm tròn `AwayFromZero`, `Total = Item total + Tax`).
- [x] 5. Không hardcode URL/kích thước cửa sổ (đọc `Settings.BaseUrl`, `Settings.TimeoutSeconds` từ `appsettings.json` qua `BaseTest`).
- [ ] 6. Chạy xanh ổn định 3 lần liên tiếp ở cả local và Chrome headless CI *(kiểm chứng toàn bộ bộ test sau khi hoàn thành Câu 2, 3, 4, 7)*.
