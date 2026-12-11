# Kiểm thử phần mềm: Unit Test trong C# / .NET 10 với xUnit

[![.NET 10 xUnit CI](https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo/actions/workflows/dotnet-xunit.yml/badge.svg)](https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo/actions/workflows/dotnet-xunit.yml)
![.NET 10 LTS](https://img.shields.io/badge/.NET-10%20LTS-512BD4?logo=dotnet&logoColor=white)
![xUnit 2.9](https://img.shields.io/badge/xUnit-2.9.3-2563EB)
![Tests Passed](https://img.shields.io/badge/Tests-53%2F53%20Passed-10B981)
![Line Coverage](https://img.shields.io/badge/Line%20Coverage-97.3%25-059669)
![Branch Coverage](https://img.shields.io/badge/Branch%20Coverage-90.3%25-1D4ED8)

> **Seminar Giữa kỳ** — Học phần **Lập trình trên Môi trường Windows** — Chuyên đề 10  
> **Giảng viên hướng dẫn:** ThS. Dương Thành Phết (Khoa CNTT — HUTECH)  
> **Nhóm thực hiện:** **Nhóm 3** — Huỳnh Hải Đăng (`24800600221`), Châu Hoàng Tuấn (`24800601031`), Nguyễn Tấn Lộc (`24800600569`), Võ Hoàng Thành (`24800600901`)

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

- **Quy mô kiểm thử:** **733/733 Unit & Integration Tests** đạt **100% Pass** liên tục qua **60 chu kỳ kiểm định** trong quá trình phát triển và tái cấu trúc.
- **03 lỗi ẩn thực tế nghiêm trọng đã được xUnit phát hiện sớm trước khi phát hành:**
  1. **SQL Server Zero-Width Unicode Collation Bypass:** Chuỗi tên đăng nhập chèn ký tự vô hình Zero-Width (`\u200B`) hoặc emoji bị SQL Server Collation bỏ qua khi so khớp, dẫn tới khớp nhầm dòng tài khoản `admin` — bộ `[Theory]` fuzzing Unicode bắt sống lỗi này, khắc phục bằng kiểm tra ký tự điều khiển + đối chiếu chặt `StringComparison.OrdinalIgnoreCase` ở tầng C#.
  2. **Ký tự Null-byte (`\0`) trong hàm băm PBKDF2:** Mật khẩu chứa `\0` có nguy cơ làm lệch xử lý chuỗi ở biên mã hóa — test biên `"Abcd1234\0"` bắt lỗi ngay, khắc phục bằng chặn triệt để `\0` qua `PasswordPolicyValidator` và dùng `Encoding.UTF8.GetBytes` nhất quán.
  3. **Lỗi điều kiện `Timeout.InfiniteTimeSpan` ở Timer tự xóa Clipboard 30s:** Do hằng `Timeout.InfiniteTimeSpan` có giá trị `-1ms`, điều kiện `effectiveDelay < Timeout.InfiniteTimeSpan` luôn trả về `false` khiến bộ đếm tự xóa API Key khỏi Clipboard sau 30 giây không bao giờ được kích hoạt — Unit Test cô lập Timer bắt lỗi trong vài mili-giây, sửa chuẩn thành `effectiveDelay > TimeSpan.Zero && effectiveDelay != Timeout.InfiniteTimeSpan`.

---

## 7. CI/CD với GitHub Actions

Mỗi lần `push` hoặc mở `pull_request` vào nhánh `main` (hoặc chạy thủ công qua `workflow_dispatch`), workflow [`.github/workflows/dotnet-xunit.yml`](.github/workflows/dotnet-xunit.yml) tự động thực hiện:

1. Cài đặt `.NET 10 SDK` trên `ubuntu-latest`.
2. `dotnet restore` và `dotnet build -c Release --no-restore`.
3. `dotnet test` kèm thu thập `XPlat Code Coverage` và xuất kết quả chuẩn `.trx`.
4. Lưu trữ artifact `xunit-test-and-coverage` để giảng viên và thành viên nhóm tải về đối chiếu.

---

## 8. Bộ Tài liệu Hướng dẫn, Kịch bản Demo & Q&A Phản biện

| Tài liệu | Định dạng | Mô tả nội dung |
| :--- | :---: | :--- |
| [**Bộ Slide Thuyết trình Chuyên đề 10 (24 trang)**](slides/Thuyet_Trinh_ChuyenDe10_UnitTest_xUnit_Nhom3.pptx) | PowerPoint (`.pptx`) | Bộ slide 16:9 nhận diện HUTECH + VJIT, kèm 3 mã QR thật (Video YouTube, PDF 16 trang, GitHub Repo), ảnh chụp thật CI/VS/PowerShell/Coverage & Speaker Notes chi tiết 25–30 phút |
| [**Cẩm nang Thực chiến & Hướng dẫn Thực hành xUnit (.NET 10)**](docs/Huong_Dan_Thuc_Hanh_xUnit.pdf) | PDF (16 trang) | Tài liệu chuẩn khoa học gắn Mã QR trên Slide: 7 phần thực hành xUnit + CI + Case Study `AiApiCostManager`, kèm **Phần 8** (4 bước đưa Unit Test vào mọi đồ án WinForms, 4 mẫu đề tài, 6 sai lầm) & **Phần 9** (Phiếu tự chấm QA Readiness Scorecard 100 điểm) ([bản Markdown](docs/Huong_Dan_Thuc_Hanh_xUnit.md)) |
| [**Kịch bản Quay Video & Live Demo (6p45s)**](docs/Kich_Ban_Quay_Video_Demo.md) | Markdown | Kịch bản chi tiết 6 phân đoạn (5 cột: mốc thời gian, cảnh quay, lệnh gõ, kết quả, lời đọc mẫu) + phương án dự phòng sự cố |
| [**Bộ 15 Câu hỏi Q&A Phản biện dự kiến**](docs/Bo_Cau_Hoi_QA_Du_Kien.md) | Markdown | 15 câu hỏi trọng tâm kèm đáp án ngắn gọn và phân công trực trả lời cho từng thành viên Nhóm 3 |

---

## 9. Video Demo

> **Đã xuất bản — Video Demo Full HD 1080p (02:25, thuyết minh tiếng Việt & phụ đề chuẩn kỹ thuật):**  
> Quay/chụp trực tiếp từ phần mềm thật: GitHub Actions CI (`34s`) → Visual Studio Test Explorer (`53/53 Passed`) → PowerShell Live Demo vòng lặp `RED → GREEN` (bắt lỗi biên `80.00%`) → ReportGenerator Code Coverage (`97.3% Line / 90.3% Branch`) → Case Study đồ án `AiApiCostManager` (`733/733 Passed`).
>
> - **Xem trực tiếp trên YouTube (QR #1 trên Slide):** https://youtu.be/tJuASS5WmOc
