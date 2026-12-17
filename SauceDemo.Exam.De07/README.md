# SauceDemo.Exam.De07 — Đề 07: Kiểm thử Tính toán Tổng tiền & Thuế 8%

![Automated Tests CI](https://github.com/dangle09/THI_KiemThu/actions/workflows/tests.yml/badge.svg)

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao cùng AI (.NET) — FPT Polytechnic
- **Mã đề:** `DE-07`
- **Chủ đề:** Kiểm thử Tính toán Tổng tiền (`Item total`), Thuế 8% (`Tax`) và Tổng thanh toán (`Total`) tại Checkout Overview
- **Trang kiểm thử:** `https://www.saucedemo.com/`
- **Thành viên nhóm (4 người):**
  - **Thành viên 1 (Architect / POM):** `dangle09` (`danglntb02258@gmail.com`)
  - **Thành viên 2 (Automation, Explicit Wait & CI):** `Giang` (`giangdntb02334@gmail.com`)
  - **Thành viên 3 (Data-Driven JSON):** Trương Đăng Khoa (`khoatdtb02366@gmail.com`)
  - **Thành viên 4 (Parallel, Logging & Failure Screenshot):** `BackTong` (`2k7bachlong@gmail.com`)

## 2. Công nghệ & Kiến trúc
- **.NET 8 / C#**
- **NUnit 4.2.2** + **NUnit3TestAdapter 4.6.0**
- **Selenium WebDriver 4.25.0** + `WebDriverWait` (không sử dụng `Thread.Sleep`)
- **Page Object Model (POM):** toàn bộ locator đặt `private` bằng CSS selector `[data-test='...']` trong `Pages/`:
  - `BasePage.cs`, `LoginPage.cs`, `InventoryPage.cs`, `CartPage.cs`, `CheckoutInfoPage.cs`, `CheckoutOverviewPage.cs`, `CheckoutCompletePage.cs`
- **Data-Driven Testing:** `TestData/price_tax_cases.json` gồm **6 tổ hợp** (1 sản phẩm rẻ nhất, 1 sản phẩm đắt nhất, 2, 3, 4 và toàn bộ 6 sản phẩm), nạp qua `PriceTaxCase.LoadCases()` và `[TestCaseSource]`
- **Parallel & Reporting:** `[Parallelizable(ParallelScope.Fixtures)]`, log `[START]` / `[STEP]` / `[END]`, xuất báo cáo `.trx`, tự động chụp ảnh màn hình vào `screenshots/` khi test FAIL
- **CI/CD:** GitHub Actions (`../.github/workflows/tests.yml`) chạy Chrome Headless khi push / Pull Request vào `main` và upload artifact `test-results-de07`

## 3. Hướng dẫn chạy kiểm thử
Yêu cầu: **.NET 8 SDK** và **Google Chrome**.

### Windows PowerShell
```powershell
dotnet restore
dotnet build
dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults

# Chạy chế độ Headless giống CI
$env:HEADLESS="true"; dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### Linux / macOS / Bash
```bash
dotnet restore
dotnet build
HEADLESS=true dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### Chạy kiểm chứng ổn định 3 lần liên tiếp (PowerShell)
```powershell
1..3 | ForEach-Object { Write-Host "=== LAN $_ ===" -ForegroundColor Green; dotnet test --logger "trx;LogFileName=run-$_.trx" --results-directory ./TestResults }
```

## 4. Báo cáo thẩm định AI (Câu 5)
Xem đầy đủ prompt, bảng chọn lọc **GIỮ / BỎ / SỬA (8 ca)** và biên bản bắt lỗi `AI_Generated_Draft.cs` tại [AI_Audit_Report.md](AI_Audit_Report.md).

## 5. Kết quả & Ảnh minh họa

### Hệ thống kiểm thử thực tế (`saucedemo.com`)
![SauceDemo Inventory](screenshots/saucedemo_inventory.jpg)

### Chứng minh chạy ổn định 3 lần liên tiếp đều XANH (`7/7 Passed, 0 Failed`)
- **Lần 1 (`40.6s`, `run-1.trx`):**
  ![Run 1 Part 1](screenshots/run1_part1.jpg)
  ![Run 1 Part 2](screenshots/run1_part2.jpg)
- **Lần 2 (`33.9s`, `run-2.trx`):**
  ![Run 2 Part 1](screenshots/run2_part1.jpg)
  ![Run 2 Part 2](screenshots/run2_part2.jpg)
- **Lần 3 (`33.9s`, `run-3.trx`):**
  ![Run 3 Part 1](screenshots/run3_part1.jpg)
  ![Run 3 Part 2](screenshots/run3_part2.jpg)

### Kiểm chứng toàn bộ bộ test Headless sau khi ghép Câu 4
- `Passed! - Failed: 0, Passed: 9, Skipped: 0, Total: 9, Duration: 33s` (`final-q4-check.trx`) — gồm `LegacyPriceTaxTests` (6 ca JSON), `AI_Generated_PriceTaxDraft` (1 ca) và `LoginErrorTests` (2 ca).

### Ảnh chụp màn hình tự động khi FAIL (Câu 4 — `BaseTest.cs`)
![Failure Screenshot](screenshots/InvalidPassword_ShouldDisplayMismatchError_20261217_125017.png)
