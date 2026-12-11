# Kiểm thử phần mềm: Unit Test trong C# / .NET 10 với xUnit

[![.NET 10 xUnit CI](https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo/actions/workflows/dotnet-xunit.yml/badge.svg)](https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo/actions/workflows/dotnet-xunit.yml)
![.NET 10 LTS](https://img.shields.io/badge/.NET-10%20LTS-512BD4?logo=dotnet&logoColor=white)
![xUnit 2.9](https://img.shields.io/badge/xUnit-2.9.3-2563EB)
![Tests Passed](https://img.shields.io/badge/Tests-53%2F53%20Passed-10B981)
![Line Coverage](https://img.shields.io/badge/Line%20Coverage-97.3%25-059669)
![Branch Coverage](https://img.shields.io/badge/Branch%20Coverage-90.3%25-1D4ED8)

> **Seminar Giữa kỳ** — Học phần **Lập trình trên Môi trường Windows**  
> **Giảng viên hướng dẫn:** ThS. Dương Thành Phết  
> **Thực hiện:** Nhóm 3 — Đại học Công nghệ TP.HCM (HUTECH)

---

## 1. Giới thiệu

Kho mã nguồn này là bộ demo **Unit Test chuẩn sư phạm bằng C# (.NET 10 LTS) và xUnit**, được thiết kế gọn gàng, chạy độc lập **100% không cần SQL Server hay kết nối Internet**, giúp trình bày trực tiếp trước lớp chỉ trong **5 phút**.

Bài toán minh họa lấy cảm hứng từ hệ thống quản trị chi phí API AI (**FinOps** — tiền đề liên kết mượt mà với đồ án cuối kỳ `AiApiCostManager`), bao gồm: tính chi phí token bằng kiểu `decimal`, kiểm tra chính sách mật khẩu, đánh giá ngưỡng cảnh báo ngân sách và điều phối cảnh báo thông qua Mocking (`NSubstitute`).

---

## 2. Cấu trúc Solution & Bộ 4 Tệp Unit Test

### Cấu trúc 2 Project trong `XUnitDemo.sln`

| Project | Target | Vai trò | Thành phần chính |
| :--- | :---: | :--- | :--- |
| `src/FinOpsDemo.Core` | `net10.0` | Thư viện nghiệp vụ thuần C# | 4 lớp dịch vụ (`CostCalculator`, `PasswordPolicyValidator`, `BudgetAlertEvaluator`, `BudgetMonitoringService`), 4 Models (`PricingModel`, `UsageRecord`, `BudgetStatus`, `PasswordStrength`) và 2 Interfaces (`IUsageRepository`, `IAlertNotifier`) |
| `tests/FinOpsDemo.Tests` | `net10.0` | Dự án kiểm thử đơn vị xUnit | 4 tệp test sư phạm (**53 test cases**), dùng `xunit` 2.9.3, `NSubstitute` 6.2.0, `AwesomeAssertions` 9.6.0, `coverlet.collector` |

### Phân bổ 4 Tệp Unit Test mẫu (53 Tests — 100% Passed)

Mọi phương thức kiểm thử đều tuân thủ quy ước đặt tên `Method_Scenario_ExpectedResult` và phân tách rõ 3 phần `// Arrange`, `// Act`, `// Assert`:

| STT | Tệp kiểm thử | Kỹ thuật xUnit minh họa | Số test |
| :-: | :--- | :--- | :-: |
| 1 | `tests/FinOpsDemo.Tests/01_FactAndAaaTests.cs` | `[Fact]`, mô hình AAA, kiểm chứng độ chính xác `decimal` (tránh sai số dấu phẩy động, làm tròn `MidpointRounding.AwayFromZero` 6 chữ số), kiểm thử ngoại lệ `ArgumentNullException` & `ArgumentOutOfRangeException` | **8** |
| 2 | `tests/FinOpsDemo.Tests/02_TheoryDataDrivenTests.cs` | Đủ cả 3 kỹ thuật Data-Driven: `[InlineData]` (biên `BudgetAlertEvaluator` `0%`–`125%` và `PasswordPolicyValidator`: 25 cases), `[MemberData]` (ma trận nhiều model AI & biên `MinCacheTokens` `-1`/`==`/`+1`: 6 cases), `[ClassData]` (`CostScenarioTestData`: 4 cases) | **35** |
| 3 | `tests/FinOpsDemo.Tests/03_LifecycleAndFixtureTests.cs` | Đặc trưng cô lập instance mới cho từng test method của xUnit (`Constructor` + `IDisposable`) và chia sẻ dữ liệu khởi tạo nặng qua `IClassFixture<PricingCatalogFixture>` | **5** |
| 4 | `tests/FinOpsDemo.Tests/04_MockingWithNSubstituteTests.cs` | Cô lập `BudgetMonitoringService` khỏi SQL Server & dịch vụ thông báo bằng `Substitute.For<IUsageRepository>()` và `Substitute.For<IAlertNotifier>()` (`Normal`, `Warning 80%`, `Exceeded 100%`, lỗi DB không gửi cảnh báo) | **5** |
| | **Tổng cộng** | | **53** |

---

## 3. Hướng dẫn chạy nhanh (3 dòng lệnh)

Yêu cầu môi trường: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (hoặc mới hơn hỗ trợ `net10.0`).

```powershell
git clone https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo.git
cd xunit-csharp-dotnet-demo
dotnet test XUnitDemo.sln -c Release --verbosity normal
```

---

## 4. Kịch bản Demo trực quan: Red → Green → Coverage

Nhóm chuẩn bị sẵn script PowerShell [`scripts/Run-RedGreenDemo.ps1`](scripts/Run-RedGreenDemo.ps1) để trình diễn vòng lặp kiểm thử tự động ngay trên terminal:

- **Chế độ thuyết trình từng bước** (dừng chờ nhấn `Enter` giữa các bước):
  ```powershell
  .\scripts\Run-RedGreenDemo.ps1
  ```
- **Chế độ chạy tự động toàn bộ** (dùng khi kiểm chứng hoặc quay video):
  ```powershell
  .\scripts\Run-RedGreenDemo.ps1 -AutoRun
  ```

### Diễn biến 4 bước trong script
1. **GREEN (Baseline):** Chạy toàn bộ 53/53 tests → đạt xanh 100%.
2. **RED (Bắt lỗi biên tức thì):** Tự động chèn lỗi biên kinh điển vào `BudgetAlertEvaluator.cs` (đổi `>=` thành `>` tại mốc cảnh báo 80%) → xUnit lập tức báo **FAILED** ngay tại test biên `80.00%` (chỉ rõ `Expected: BudgetStatus.Warning`, `Actual: BudgetStatus.Normal`).
3. **GREEN (Sửa lỗi & Phục hồi an toàn):** Tự động khôi phục nguyên bản `BudgetAlertEvaluator.cs` (bọc trong khối `try { ... } finally { ... }` đảm bảo mã nguồn luôn sạch kể cả khi bấm `Ctrl+C`) → chạy lại xanh 100%.
4. **COVERAGE:** Thu thập `XPlat Code Coverage` (Cobertura) và xuất báo cáo HTML trực quan tại `./coverage-report/index.html` (yêu cầu `dotnet tool install -g dotnet-reportgenerator-globaltool`).

---

## 5. Kết quả Kiểm thử & Code Coverage thực tế

### Tổng hợp kết quả chạy xUnit (Release Build)

![Tổng hợp kết quả kiểm thử xUnit](docs/assets/test_results_summary.png)

### Báo cáo Code Coverage (`FinOpsDemo.Core`)

![Báo cáo Code Coverage FinOpsDemo.Core](docs/assets/coverage_summary.png)

| Lớp trong `FinOpsDemo.Core` | Line Coverage | Branch Coverage |
| :--- | :---: | :---: |
| `BudgetAlertEvaluator` | **100.0%** (13/13) | **100.0%** (8/8) |
| `PasswordPolicyValidator` | **100.0%** (27/27) | **96.4%** (27/28) |
| `BudgetMonitoringService` | **100.0%** (30/30) | **66.6%** (8/12) |
| `CostCalculator` | **92.3%** (24/26) | **100.0%** (4/4) |
| `UsageRecord` (Record DTO) | **100.0%** (9/9) | N/A (0/0) |
| `PricingModel` (Record DTO) | **85.7%** (6/7) | N/A (0/0) |
| **Toàn bộ Assembly** | **97.3%** (109/112) | **90.3%** (47/52) |

---

## 6. Case Study Thực tế: Áp dụng xUnit vào Đồ án `AiApiCostManager`

Từ nền tảng kỹ thuật trình bày trong kho demo này, Nhóm 3 mở rộng và áp dụng xUnit vào đồ án ứng dụng Windows **AiApiCostManager** (quản lý chi phí API AI đa nhà cung cấp):

- **Quy mô kiểm thử:** **733 Unit & Integration Tests** đạt **100% Pass** liên tục qua **60 chu kỳ kiểm định** trong quá trình phát triển và tái cấu trúc.
- **3 lỗi thực tế nghiêm trọng đã được xUnit phát hiện sớm trước khi phát hành:**
  1. **Sai lệch tính chi phí prompt cache ở vùng biên `MinCacheTokens`:** Nhờ bộ `[MemberData]` kiểm tra ngưỡng `-1 / == / +1`, nhóm phát hiện lỗi áp dụng nhầm hệ số giảm giá cache đọc khi tổng token cache chưa chạm ngưỡng tối thiểu của nhà cung cấp.
  2. **Trượt mốc cảnh báo ngân sách tại đúng `80.00%` và `100.00%`:** Bộ `[InlineData]` biên phát hiện lỗi so sánh `>` thay vì `>=` khiến cảnh báo bị bỏ sót đúng tại ngưỡng kích hoạt.
  3. **Rò rỉ cảnh báo giả khi giao dịch lưu DB thất bại:** Bộ test Mocking với `NSubstitute` đảm bảo khi tầng Repository ném ngoại lệ kết nối, hệ thống tuyệt đối không gửi thông báo cảnh báo sai cho người dùng.

---

## 7. CI/CD với GitHub Actions

Mỗi lần `push` hoặc mở `pull_request` vào nhánh `main` (hoặc chạy thủ công qua `workflow_dispatch`), workflow [`.github/workflows/dotnet-xunit.yml`](.github/workflows/dotnet-xunit.yml) tự động thực hiện:

1. Cài đặt `.NET 10 SDK` trên `ubuntu-latest`.
2. `dotnet restore` và `dotnet build -c Release --no-restore`.
3. `dotnet test` kèm thu thập `XPlat Code Coverage` và xuất kết quả chuẩn `.trx`.
4. Lưu trữ artifact `xunit-test-and-coverage` để giảng viên và thành viên nhóm tải về đối chiếu.

---

## 8. Video Demo

> **Trạng thái:** Đang cập nhật — Nhóm sẽ gắn liên kết video demo thực tế (`Run-RedGreenDemo.ps1` + GitHub Actions CI) ngay sau khi hoàn tất ghi hình.
>
> - **Link Video Demo (YouTube / Google Drive):** _[Sẽ cập nhật sau khi quay xong]_
