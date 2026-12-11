# CẨM NANG THỰC CHIẾN & HƯỚNG DẪN THỰC HÀNH
## UNIT TEST TRONG C# / .NET 10 VỚI XUNIT CHO ĐỒ ÁN PHẦN MỀM

---

| Thông tin học phần | Chi tiết |
| :--- | :--- |
| **Trường** | Đại học Công nghệ TP.HCM (**HUTECH**) — Khoa Công nghệ Thông tin / Viện Công nghệ Việt – Nhật (VJIT) |
| **Học phần** | Lập trình trên Môi trường Windows |
| **Chuyên đề** | Chuyên đề 10: **Kiểm thử phần mềm: Unit Test trong C#/.NET với xUnit** |
| **Giảng viên hướng dẫn** | **ThS. Dương Thành Phết** |
| **Nhóm thực hiện** | **Nhóm 3** |
| **Mã nguồn GitHub** | [https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo](https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo) |

### Danh sách thành viên Nhóm 3

| STT | Họ và tên | MSSV | Vai trò trong chuyên đề |
| :-: | :--- | :---: | :--- |
| 1 | **Huỳnh Hải Đăng** | `24800600221` | Tổng quan kiểm thử, kiến trúc 3 lớp & AAA với `[Fact]` |
| 2 | **Châu Hoàng Tuấn** | `24800601031` | Kiểm thử hướng dữ liệu `[Theory]` (`InlineData`, `MemberData`, `ClassData`) |
| 3 | **Nguyễn Tấn Lộc** | `24800600569` | Vòng đời xUnit, `IClassFixture` & Mocking với `NSubstitute` |
| 4 | **Võ Hoàng Thành** | `24800600901` | Live Demo Red–Green–Coverage, CI GitHub Actions & Case Study `AiApiCostManager` |

---

## MỤC LỤC

1. [Phần 1 — Cài đặt môi trường & Khởi tạo dự án xUnit (.NET 10)](#phần-1--cài-đặt-môi-trường--khởi-tạo-dự-án-xunit-net-10)
2. [Phần 2 — Kiến trúc 3 lớp & Mô hình AAA với `[Fact]`](#phần-2--kiến-trúc-3-lớp--mô-hình-aaa-với-fact)
3. [Phần 3 — Kiểm thử hướng dữ liệu với `[Theory]`](#phần-3--kiểm-thử-hướng-dữ-liệu-với-theory)
4. [Phần 4 — Vòng đời thực thi & Fixture trong xUnit](#phần-4--vòng-đời-thực-thi--fixture-trong-xunit)
5. [Phần 5 — Cô lập phụ thuộc (Mocking) bằng `NSubstitute`](#phần-5--cô-lập-phụ-thuộc-mocking-bằng-nsubstitute)
6. [Phần 6 — Đo Code Coverage & Tự động hóa CI trên GitHub Actions](#phần-6--đo-code-coverage--tự-động-hóa-ci-trên-github-actions)
7. [Phần 7 — Case Study thực tế từ đồ án `AiApiCostManager`](#phần-7--case-study-thực-tế-từ-đồ-án-aiapicostmanager)
8. [Phần 8 — Cẩm nang 4 bước đưa Unit Test vào một đồ án WinForms bất kỳ (trong 15 phút)](#phần-8--cẩm-nang-4-bước-đưa-unit-test-vào-một-đồ-án-winforms-bất-kỳ-trong-15-phút)
9. [Phần 9 — Phiếu Tự Kiểm Đánh giá Chất lượng Kiểm thử cho Nhóm Đồ án (QA Readiness Scorecard)](#phần-9--phiếu-tự-kiểm-đánh-giá-chất-lượng-kiểm-thử-cho-nhóm-đồ-án-qa-readiness-scorecard)

---

## Phần 1 — Cài đặt môi trường & Khởi tạo dự án xUnit (.NET 10)

### 1.1. Yêu cầu công cụ
- **.NET 10 SDK (LTS)** (tải từ [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0)). Kiểm tra phiên bản bằng lệnh `dotnet --list-sdks`.
- **Visual Studio 2022/2026** (workload *.NET desktop development*) hoặc **Visual Studio Code** cài tiện ích *C# Dev Kit*.
- **Git** để quản lý phiên bản và đồng bộ với GitHub Actions CI.
- **ReportGenerator** (tùy chọn để sinh báo cáo HTML Code Coverage): `dotnet tool install -g dotnet-reportgenerator-globaltool`.

### 1.2. Khởi tạo Solution & hai Project bằng .NET CLI

Giải pháp `XUnitDemo.sln` được thiết kế gọn nhẹ, **100% thuần C# (.NET 10)**, chạy hoàn toàn độc lập không cần SQL Server hay kết nối Internet:

```powershell
# 1. Tạo Solution định dạng .sln truyền thống
dotnet new sln -n XUnitDemo --format sln

# 2. Tạo dự án thư viện nghiệp vụ (Class Library) chạy trên net10.0
dotnet new classlib -n FinOpsDemo.Core -o src/FinOpsDemo.Core -f net10.0

# 3. Tạo dự án kiểm thử xUnit chạy trên net10.0
dotnet new xunit -n FinOpsDemo.Tests -o tests/FinOpsDemo.Tests -f net10.0

# 4. Đưa cả 2 dự án vào Solution và gắn tham chiếu từ Tests -> Core
dotnet sln XUnitDemo.sln add src/FinOpsDemo.Core/FinOpsDemo.Core.csproj tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj
dotnet add tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj reference src/FinOpsDemo.Core/FinOpsDemo.Core.csproj

# 5. Cài đặt các gói NuGet phục vụ Mocking, Assertion và đo Code Coverage
dotnet add tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj package xunit
dotnet add tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj package xunit.runner.visualstudio
dotnet add tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj package Microsoft.NET.Test.Sdk
dotnet add tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj package coverlet.collector
dotnet add tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj package NSubstitute
dotnet add tests/FinOpsDemo.Tests/FinOpsDemo.Tests.csproj package AwesomeAssertions
```

### 1.3. Vai trò các gói NuGet & Lý do chọn `AwesomeAssertions`

| Gói NuGet | Phiên bản sử dụng | Vai trò trong dự án kiểm thử |
| :--- | :---: | :--- |
| `xunit` | `2.9.3` | Framework kiểm thử đơn vị chính (`[Fact]`, `[Theory]`, `Assert`, `IClassFixture`) |
| `xunit.runner.visualstudio` | `4.0.2` | Adapter giúp Test Explorer (Visual Studio) và `dotnet test` phát hiện, thực thi test |
| `Microsoft.NET.Test.Sdk` | `18.13.0` | Test Host và hạ tầng chạy kiểm thử của .NET SDK |
| `coverlet.collector` | `10.1.1` | Bộ thu thập độ phủ mã nguồn `XPlat Code Coverage` (định dạng Cobertura XML) |
| `NSubstitute` | `6.2.0` | Tạo Stub & Mock gọn nhẹ theo cú pháp tự nhiên, không rườm rà lambda |
| `AwesomeAssertions` | `9.6.0` | Thư viện khẳng định đọc như tiếng Anh tự nhiên (`.Should().Be(...)`) |

> **Lưu ý quan trọng về bản quyền — Tại sao chọn `AwesomeAssertions` thay cho `FluentAssertions v8+`?**  
> Kể từ phiên bản **v8.0** (01/2025), `FluentAssertions` chuyển sang giấy phép thương mại trả phí của Xceed Software cho mục đích sử dụng trong doanh nghiệp. Cộng đồng .NET đã tách nhánh (fork) trực tiếp từ bản v7 mã nguồn mở thành **`AwesomeAssertions`** theo giấy phép **Apache 2.0** hoàn toàn miễn phí cho cả học thuật lẫn thương mại, đồng thời giữ nguyên cú pháp `.Should()` quen thuộc và liên tục hỗ trợ .NET 10.

### 1.4. Cấu trúc thư mục thực tế của giải pháp

```text
XUnitDemo.sln
├── src/FinOpsDemo.Core/
│   ├── Models/       (PricingModel, UsageRecord, BudgetStatus, PasswordStrength)
│   ├── Interfaces/   (IUsageRepository, IAlertNotifier)
│   └── Services/     (CostCalculator, PasswordPolicyValidator, BudgetAlertEvaluator, BudgetMonitoringService)
└── tests/FinOpsDemo.Tests/
    ├── 01_FactAndAaaTests.cs            (8 tests)
    ├── 02_TheoryDataDrivenTests.cs      (35 tests)
    ├── 03_LifecycleAndFixtureTests.cs   (5 tests)
    └── 04_MockingWithNSubstituteTests.cs (5 tests)
```

---

## Phần 2 — Kiến trúc 3 lớp & Mô hình AAA với `[Fact]`

### 2.1. Tại sao KHÔNG viết logic nghiệp vụ trong `btnCalculate_Click` của WinForms?

Một sai lầm phổ biến khi lập trình ứng dụng Windows Forms là viết toàn bộ công thức tính tiền, kiểm tra điều kiện và câu lệnh SQL ngay bên trong sự kiện nút bấm (`btnCalculate_Click`):

- **Không thể gọi tự động từ xUnit:** Sự kiện gắn chặt vào `TextBox.Text`, `Label.Text`, `MessageBox.Show()` và luồng giao diện đơn luồng (STA Thread).
- **Không chạy được trên CI Linux (`ubuntu-latest`):** Project WinForms phụ thuộc `net10.0-windows`, còn thư viện thuần `FinOpsDemo.Core` (`net10.0`) chạy được trên cả Windows, Linux và macOS trong vài trăm mili-giây.
- **Khó bảo trì và dễ phát sinh lỗi dây chuyền:** Sửa giao diện vô tình làm hỏng công thức tính tiền.

**Giải pháp — Tách kiến trúc 3 lớp rõ ràng:**

1. **Presentation Layer (WinForms / WPF):** Chỉ nhận dữ liệu từ người dùng, gọi Service và hiển thị kết quả.
2. **Core Business Layer (`FinOpsDemo.Core`):** Chứa các lớp nghiệp vụ thuần túy (`CostCalculator`, `PasswordPolicyValidator`, `BudgetAlertEvaluator`, `BudgetMonitoringService`) — **đây là nơi tập trung viết Unit Test**.
3. **Infrastructure Layer (SQL Server / Email / Toast):** Ẩn sau các Interface (`IUsageRepository`, `IAlertNotifier`) để thay thế bằng Mock khi kiểm thử.

### 2.2. Quy tắc đặt tên & Mô hình chuẩn AAA

Mọi phương thức kiểm thử tuân theo cấu trúc đặt tên **`Method_Scenario_ExpectedResult`** để ngay khi một test thất bại, tên hàm đã mô tả chính xác lỗi nằm ở đâu mà không cần mở mã nguồn. Bên trong hàm luôn chia rõ 3 khối:

- **`// Arrange` (Chuẩn bị):** Khởi tạo đối tượng cần kiểm thử (SUT — *System Under Test*) và dữ liệu đầu vào.
- **`// Act` (Thực thi):** Gọi đúng một hành vi / phương thức cần kiểm chứng.
- **`// Assert` (Khẳng định):** Đối chiếu kết quả thực tế với giá trị kỳ vọng hoặc ngoại lệ mong đợi.

### 2.3. Ví dụ thực tế từ `01_FactAndAaaTests.cs`

Lớp `CostCalculator` tính chi phí mỗi lượt gọi API AI bằng `100% decimal`, làm tròn 6 chữ số thập phân theo `MidpointRounding.AwayFromZero` và kiểm tra đầu vào âm / `null`. Dưới đây là các kịch bản `[Fact]` tiêu biểu:

```csharp
[Fact]
public void CalculateTurnCost_StandardTokensWithoutCache_ReturnsExactDecimalCost()
{
    // Arrange
    var calculator = new CostCalculator();

    // Act
    decimal actualCost = calculator.CalculateTurnCost(
        ClaudeSonnet,
        uncachedInputTokens: 10_000,
        cacheWriteTokens: 0,
        cacheReadTokens: 0,
        outputTokens: 2_000);

    // Assert
    // 10,000 * $3/1M = $0.03; 2,000 * $15/1M = $0.03 => tổng = $0.06
    Assert.Equal(0.06m, actualCost);
}

[Fact]
public void CalculateTurnCost_SummingFractionalTurns_AvoidsFloatingPointDrift()
{
    // Arrange
    var calculator = new CostCalculator();
    var unitModel = new PricingModel("unit-rate", InputPricePerMillionUsd: 1.00m, OutputPricePerMillionUsd: 1.00m);

    // Act
    // Nếu dùng double: 0.1d + 0.2d = 0.30000000000000004 (sai số dấu phẩy động IEEE-754)
    decimal turn1 = calculator.CalculateTurnCost(unitModel, 100_000, 0, 0, 0);
    decimal turn2 = calculator.CalculateTurnCost(unitModel, 200_000, 0, 0, 0);
    decimal total = turn1 + turn2;

    // Assert
    turn1.Should().Be(0.1m);
    turn2.Should().Be(0.2m);
    total.Should().Be(0.3m);
}

[Fact]
public void CalculateTurnCost_NegativeInputTokens_ThrowsArgumentOutOfRangeException()
{
    // Arrange
    var calculator = new CostCalculator();

    // Act
    ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
        () => calculator.CalculateTurnCost(ClaudeSonnet, -1, 0, 0, 100));

    // Assert
    Assert.Equal("uncachedInputTokens", ex.ParamName);
}
```

> **Điểm nhấn kỹ thuật:** Bài test `CalculateTurnCost_MidpointAtSeventhDecimal_RoundsAwayFromZeroToSixDecimals` kiểm chứng giá trị `0.0000025m` phải làm tròn thành `0.000003m` (nếu quên tham số `MidpointRounding.AwayFromZero`, mặc định `ToEven` của C# sẽ cho `0.000002m` và test lập tức báo lỗi).

---

## Phần 3 — Kiểm thử hướng dữ liệu với `[Theory]`

Thay vì sao chép một hàm `[Fact]` ra hàng chục bản chỉ để đổi tham số đầu vào, xUnit cung cấp **`[Theory]`** kết hợp với 3 nguồn dữ liệu linh hoạt, được minh họa trọn vẹn trong `02_TheoryDataDrivenTests.cs` (**35 test cases**).

### 3.1. `[InlineData]` — Kiểm thử giá trị biên (*Boundary Value Analysis*)

Dùng cho dữ liệu đơn giản, dễ nhìn thấy ngay phía trên phương thức kiểm thử. Dưới đây là bài test biên cho `BudgetAlertEvaluator.Evaluate` (các mốc `0%`, `79.99%`, `80.00%`, `99.99%`, `100.00%`, `125.00%`):

```csharp
[Theory]
[InlineData("0.00", "100.00", 80, BudgetStatus.Normal)]
[InlineData("79.99", "100.00", 80, BudgetStatus.Normal)]
[InlineData("80.00", "100.00", 80, BudgetStatus.Warning)]
[InlineData("99.99", "100.00", 80, BudgetStatus.Warning)]
[InlineData("100.00", "100.00", 80, BudgetStatus.Exceeded)]
[InlineData("125.00", "100.00", 80, BudgetStatus.Exceeded)]
public void Evaluate_SpendBoundaryPercentages_ReturnsExpectedBudgetStatus(
    string monthlySpendText,
    string budgetCapText,
    int warningThresholdPct,
    BudgetStatus expectedStatus)
{
    // Arrange
    decimal monthlySpendUsd = decimal.Parse(monthlySpendText, CultureInfo.InvariantCulture);
    decimal budgetCapUsd = decimal.Parse(budgetCapText, CultureInfo.InvariantCulture);

    // Act
    BudgetStatus actualStatus = _alertEvaluator.Evaluate(monthlySpendUsd, budgetCapUsd, warningThresholdPct);

    // Assert
    actualStatus.Should().Be(expectedStatus);
}
```

Ngoài ra, `[InlineData]` còn kiểm chứng 14 kịch bản chính sách mật khẩu trong `PasswordPolicyValidator` (`null`, rỗng, dưới 8 ký tự, khoảng trắng đầu/cuối, ký tự null-byte `\0`, thiếu chữ hoa/thường/số, mức `Medium`, và mức `Strong` khi `>= 12` ký tự kèm ký tự đặc biệt).

> **Mẹo C# thực chiến — Vì sao `[InlineData]` KHÔNG nhận trực tiếp hằng `decimal`?**  
> Theo đặc tả ngôn ngữ C# / siêu dữ liệu .NET (ECMA-335), tham số của một *Attribute* chỉ chấp nhận các hằng nguyên thủy compile-time (`bool`, `int`, `long`, `double`, `string`, `enum`, `Type`, mảng 1 chiều). Kiểu `decimal` là một `struct` 128-bit nên viết `[InlineData(79.99m)]` sẽ gây **lỗi biên dịch CS0182**.  
> **Cách xử lý sạch nhất:** Truyền giá trị dạng chuỗi (`"79.99"`) rồi phân tích bằng `decimal.Parse(text, CultureInfo.InvariantCulture)`. Cách này tránh hoàn toàn sai số chuyển đổi từ `double` sang `decimal`, đồng thời tránh lỗi khác biệt dấu thập phân `,` / `.` giữa máy Windows tiếng Việt và máy chủ CI tiếng Anh.

### 3.2. `[MemberData]` — Kiểm thử ma trận ngưỡng `MinCacheTokens` (`-1`, `==`, `+1`)

Khi dữ liệu chứa trực tiếp kiểu `decimal`, nhiều tham số hoặc cần sinh động từ thuộc tính/phương thức `static`, ta sử dụng `[MemberData]`:

```csharp
public static IEnumerable<object[]> CacheThresholdMatrixData()
{
    // Claude Sonnet 4: Input $3/M, Write 1.25x, Read 0.10x, MinCacheTokens = 1024
    yield return ["claude-below-min (-1)", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 0, 1023, 0.003069m];
    yield return ["claude-exact-min (==)", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 0, 1024, 0.000307m];
    yield return ["claude-above-min (+1)", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 0, 1025, 0.000308m];

    // Gemini 2.5 Pro: Input $1.25/M, Write 1.00x, Read 0.25x, MinCacheTokens = 2048
    yield return ["gemini-below-min (-1)", 1.25m, 10.00m, 1.00m, 0.25m, 2048, 1000, 1047, 0.002559m];
    yield return ["gemini-exact-min (==)", 1.25m, 10.00m, 1.00m, 0.25m, 2048, 1000, 1048, 0.001578m];
    yield return ["gemini-above-min (+1)", 1.25m, 10.00m, 1.00m, 0.25m, 2048, 1001, 1048, 0.001579m];
}

[Theory]
[MemberData(nameof(CacheThresholdMatrixData))]
public void CalculateTurnCost_CacheThresholdBoundaries_AppliesStandardOrCachedRate(
    string scenarioId, decimal inputPricePerMillion, decimal outputPricePerMillion,
    decimal cacheWriteMultiplier, decimal cacheReadMultiplier, int minCacheTokens,
    int cacheWriteTokens, int cacheReadTokens, decimal expectedUsd)
{
    // Arrange -> Act -> Assert
    var model = new PricingModel(scenarioId, inputPricePerMillion, outputPricePerMillion,
        cacheWriteMultiplier, cacheReadMultiplier, minCacheTokens);

    decimal actualUsd = _costCalculator.CalculateTurnCost(model, 0, cacheWriteTokens, cacheReadTokens, 0);
    actualUsd.Should().Be(expectedUsd);
}
```

### 3.3. `[ClassData]` — Tách riêng bộ dữ liệu tái sử dụng giữa nhiều lớp test

Khi kịch bản dữ liệu lớn hoặc cần dùng chung cho nhiều test class, ta đóng gói vào một lớp cài đặt `IEnumerable<object[]>` (như `CostScenarioTestData` kiểm chứng 4 kịch bản thực tế cho GPT-4.1, Claude Sonnet 4 và Gemini 2.5 Flash):

```csharp
public sealed class CostScenarioTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return ["gpt-4.1-short-qa", 2.00m, 8.00m, 1.00m, 0.25m, 1024, 2_000, 0, 0, 500, 0.008m];
        yield return ["claude-sonnet-warm-cache", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 1_000, 0, 50_000, 1_000, 0.033m];
        yield return ["claude-sonnet-cache-write", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 1_000, 20_000, 0, 1_000, 0.093m];
        yield return ["gemini-2.5-flash-batch", 0.30m, 2.50m, 1.00m, 0.25m, 1024, 100_000, 0, 400_000, 10_000, 0.085m];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

[Theory]
[ClassData(typeof(CostScenarioTestData))]
public void CalculateTurnCost_MultiModelScenariosFromClassData_ReturnsExpectedUsd(/* ... */) { /* ... */ }
```

---

## Phần 4 — Vòng đời thực thi & Fixture trong xUnit

### 4.1. Khác biệt cốt lõi của xUnit so với NUnit / MSTest

Triết lý thiết kế lớn nhất của xUnit là **cô lập tuyệt đối giữa các bài kiểm thử** bằng cách tận dụng sẵn cú pháp hướng đối tượng chuẩn của C# thay vì tạo ra nhiều attribute phụ:

| Giai đoạn vòng đời | NUnit | MSTest | **xUnit (Khuyến nghị hiện đại)** |
| :--- | :--- | :--- | :--- |
| Khởi tạo trước mỗi test | `[SetUp]` | `[TestInitialize]` | **`Constructor` của Test Class** (tạo instance mới) |
| Dọn dẹp sau mỗi test | `[TearDown]` | `[TestCleanup]` | **`IDisposable.Dispose()`** (hoặc `IAsyncLifetime`) |
| Chia sẻ tài nguyên nặng trong 1 class | `[OneTimeSetUp]` | `[ClassInitialize]` | **`IClassFixture<TFixture>`** |
| Chia sẻ tài nguyên giữa nhiều class | `[SetUpFixture]` | `[AssemblyInitialize]` | **`ICollectionFixture<TFixture>`** |

Mỗi khi xUnit chạy một phương thức `[Fact]` hoặc một dòng `[Theory]`, nó **khởi tạo một thực thể (instance) hoàn toàn mới** của lớp test, chạy hàm test rồi gọi `Dispose()`. Nhờ đó, một test sửa đổi biến thành viên (`_perTestCounter`, `_perTestAuditLog`) **không bao giờ làm rò rỉ trạng thái** sang test kế tiếp.

### 4.2. Minh họa `Constructor` + `IDisposable` & `IClassFixture<PricingCatalogFixture>`

Trong `03_LifecycleAndFixtureTests.cs`, danh mục bảng giá gồm 4 model AI (`PricingCatalogFixture`) chỉ được nạp **đúng 1 lần** (`LoadCount == 1`) cho toàn bộ lớp test, trong khi biến cục bộ `_perTestCounter` luôn được reset về `0` ở mỗi test:

```csharp
public sealed class PricingCatalogFixture : IDisposable
{
    public Guid FixtureId { get; } = Guid.NewGuid();
    public int LoadCount { get; }
    public bool IsDisposed { get; private set; }
    public IReadOnlyDictionary<string, PricingModel> Catalog { get; }

    public PricingCatalogFixture()
    {
        Catalog = new Dictionary<string, PricingModel>(StringComparer.OrdinalIgnoreCase)
        {
            ["gpt-4.1"] = new("gpt-4.1", 2.00m, 8.00m, 1.00m, 0.25m, 1024),
            ["claude-sonnet-4"] = new("claude-sonnet-4", 3.00m, 15.00m, 1.25m, 0.10m, 1024),
            ["gemini-2.5-pro"] = new("gemini-2.5-pro", 1.25m, 10.00m, 1.00m, 0.25m, 2048),
            ["gemini-2.5-flash"] = new("gemini-2.5-flash", 0.30m, 2.50m, 1.00m, 0.25m, 1024)
        };
        LoadCount = 1;
    }

    public PricingModel GetRequiredModel(string modelId) => Catalog[modelId];
    public void Dispose() => IsDisposed = true;
}

public sealed class LifecycleAndFixtureTests : IClassFixture<PricingCatalogFixture>, IDisposable
{
    private readonly PricingCatalogFixture _fixture;
    private readonly List<string> _perTestAuditLog;
    private int _perTestCounter;

    public LifecycleAndFixtureTests(PricingCatalogFixture fixture)
    {
        _fixture = fixture;                        // Dùng chung duy nhất 1 instance Fixture
        _perTestAuditLog = ["constructor-setup"];  // Tạo mới hoàn toàn cho từng test
        _perTestCounter = 0;
    }

    public void Dispose() => _perTestAuditLog.Clear();

    [Fact]
    public void InstanceIsolation_SecondTestMutatesState_DoesNotLeakStateFromOtherTests()
    {
        // Arrange — luôn khởi đầu từ 0 dù test trước đã tăng biến này
        int initialCounter = _perTestCounter;

        // Act
        _perTestCounter += 99;

        // Assert
        initialCounter.Should().Be(0);
        _perTestCounter.Should().Be(99);
    }
}
```

---

## Phần 5 — Cô lập phụ thuộc (Mocking) bằng `NSubstitute`

### 5.1. Phân biệt Stub và Mock trong Unit Test

Lớp `BudgetMonitoringService` điều phối 4 bước: tính chi phí qua `CostCalculator` → lưu vào `IUsageRepository.SaveAsync` → đọc tổng chi tiêu tháng `IUsageRepository.GetMonthlySpendAsync` → đánh giá ngưỡng và gọi `IAlertNotifier.NotifyAsync` khi đạt `Warning` hoặc `Exceeded`. Để kiểm thử lớp này mà **không cần SQL Server hay dịch vụ gửi thông báo thật**, ta dùng `NSubstitute` đóng 2 vai trò:

| Tiêu chí | **Stub** (Giả lập đầu vào) | **Mock** (Kiểm chứng hành vi tương tác) |
| :--- | :--- | :--- |
| **Mục đích** | Trả về dữ liệu cố định hoặc ném ngoại lệ giả lập để dẫn luồng chạy của SUT | Xác minh SUT có gọi đúng phương thức, đúng số lần và đúng tham số hay không |
| **Cú pháp `NSubstitute`** | `.Returns(80.00m)` hoặc `.ThrowsAsync(new InvalidOperationException(...))` | `.Received(1).NotifyAsync(...)` hoặc `.DidNotReceiveWithAnyArgs().NotifyAsync(...)` |
| **Áp dụng trong demo** | Giả lập `GetMonthlySpendAsync` trả về `50$`, `80$`, `105.50$` hoặc lỗi DB | Xác nhận `NotifyAsync` **KHÔNG** gọi ở mức `Normal`/lỗi DB, và gọi **đúng 1 lần** khi `Warning`/`Exceeded` |

### 5.2. Trích đoạn thực tế từ `04_MockingWithNSubstituteTests.cs`

```csharp
[Fact]
public async Task RecordUsageAndCheckAsync_MonthlySpendReachesWarning_ReturnsWarningAndNotifiesOnce()
{
    // Arrange (STUB: giả lập tổng chi tiêu tháng đạt đúng 80% ngân sách)
    UsageRecord usage = CreateSampleUsageRecord();
    _repository
        .GetMonthlySpendAsync("proj-hutech", 2026, 12, Arg.Any<CancellationToken>())
        .Returns(80.00m);

    // Act
    BudgetStatus status = await _service.RecordUsageAndCheckAsync(
        usage, budgetCapUsd: 100.00m, warningThresholdPct: 80);

    // Assert (MOCK: xác minh NotifyAsync được gọi đúng 1 lần với đúng tham số)
    status.Should().Be(BudgetStatus.Warning);

    await _notifier.Received(1).NotifyAsync(
        "proj-hutech",
        BudgetStatus.Warning,
        80.00m,
        100.00m,
        Arg.Any<CancellationToken>());
}

[Fact]
public async Task RecordUsageAndCheckAsync_RepositoryThrowsOnSave_PropagatesExceptionAndDoesNotNotify()
{
    // Arrange (STUB: giả lập mất kết nối SQL Server)
    UsageRecord usage = CreateSampleUsageRecord();
    _repository
        .SaveAsync(Arg.Any<UsageRecord>(), Arg.Any<CancellationToken>())
        .ThrowsAsync(new InvalidOperationException("SQL Server connection lost"));

    // Act
    Func<Task> act = () => _service.RecordUsageAndCheckAsync(usage, budgetCapUsd: 100.00m);

    // Assert (MOCK: đảm bảo không đọc tổng chi tiêu và không gửi cảnh báo giả)
    await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*SQL Server*");
    await _notifier.DidNotReceiveWithAnyArgs().NotifyAsync(default!, default, default, default, default);
}
```

---

## Phần 6 — Đo Code Coverage & Tự động hóa CI trên GitHub Actions

### 6.1. Đo Code Coverage cục bộ và xuất báo cáo HTML

Chạy 2 lệnh sau tại thư mục gốc của kho mã nguồn để thu tệp `coverage.cobertura.xml` và sinh giao diện HTML xem từng dòng lệnh xanh/đỏ:

```powershell
# 1. Chạy toàn bộ test Release kèm thu thập XPlat Code Coverage
dotnet test XUnitDemo.sln -c Release --collect:"XPlat Code Coverage" --results-directory ./TestResults

# 2. Sinh báo cáo HTML trực quan bằng ReportGenerator
reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:"Html;TextSummary"
```

Ngoài ra, sinh viên có thể chạy kịch bản tự động 4 bước (**GREEN → RED → GREEN → COVERAGE**) bằng lệnh `.\scripts\Run-RedGreenDemo.ps1` (hoặc thêm `-AutoRun` để chạy liên tục).

### 6.2. Kết quả thực đo trên `XUnitDemo.sln`

![Tổng hợp kết quả kiểm thử xUnit](assets/test_results_summary.png)

![Báo cáo Code Coverage FinOpsDemo.Core](assets/coverage_summary.png)

| Lớp trong `FinOpsDemo.Core` | Line Coverage | Branch Coverage | Ghi chú |
| :--- | :---: | :---: | :--- |
| `BudgetAlertEvaluator` | **100,0%** (13/13) | **100,0%** (8/8) | Phủ trọn vẹn toàn bộ biên và ngoại lệ |
| `PasswordPolicyValidator` | **100,0%** (27/27) | **96,4%** (27/28) | Phủ đầy đủ các quy tắc ký tự & null-byte |
| `BudgetMonitoringService` | **100,0%** (30/30) | **66,6%** (8/12) | 4 nhánh còn lại là guard null constructor |
| `CostCalculator` | **92,3%** (24/26) | **100,0%** (4/4) | Phủ 100% nhánh ngưỡng `MinCacheTokens` |
| `UsageRecord` | **100,0%** (9/9) | N/A (0/0) | Record DTO không có nhánh điều kiện |
| `PricingModel` | **85,7%** (6/7) | N/A (0/0) | Record DTO không có nhánh điều kiện |
| **Toàn bộ `FinOpsDemo.Core`** | **97,3%** (109/112) | **90,3%** (47/52) | **Vượt chuẩn chất lượng ≥ 95% Line Coverage** |

### 6.3. Tự động hóa kiểm thử liên tục (CI) với GitHub Actions

Tệp `.github/workflows/dotnet-xunit.yml` đảm bảo mọi commit đẩy lên nhánh `main` hoặc Pull Request đều tự động biên dịch và kiểm thử trên máy chủ Linux (`ubuntu-latest`) sạch, chặn ngay mã lỗi trước khi gộp nhánh:

```yaml
name: .NET 10 xUnit CI
on:
  push:        { branches: [ main ] }
  pull_request: { branches: [ main ] }
  workflow_dispatch:

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: '10.0.x' }
      - run: dotnet restore XUnitDemo.sln
      - run: dotnet build XUnitDemo.sln --configuration Release --no-restore
      - run: >-
          dotnet test XUnitDemo.sln --configuration Release --no-build
          --collect:"XPlat Code Coverage"
          --results-directory ./TestResults
          --logger "trx;LogFileName=test-results.trx"
      - uses: actions/upload-artifact@v4
        if: always()
        with:
          name: xunit-test-and-coverage
          path: ./TestResults
```

---

## Phần 7 — Case Study thực tế từ đồ án `AiApiCostManager`

Từ nền tảng kỹ thuật trong kho demo này, Nhóm 3 đã áp dụng xUnit vào đồ án ứng dụng Windows **AiApiCostManager** (quản lý chi phí, định mức và khóa API cho nhiều mô hình AI).

### 7.1. Quy mô kiểm thử thực tế
- **733 / 733 tests Pass 100%** (bao phủ tầng tính phí đa nhà cung cấp, bảo mật mật khẩu & khóa API, kiểm tra truy vấn và điều phối cảnh báo ngân sách).
- Duy trì xanh bền vững qua **60 chu kỳ kiểm định liên tiếp** trong suốt quá trình thêm tính năng và tái cấu trúc kiến trúc.

### 7.2. 03 lỗi ẩn thực tế đã được xUnit "bắt sống" trước khi phát hành

| STT | Lỗi thực tế được phát hiện | Cơ chế gây lỗi & Rủi ro sản phẩm | Cách xUnit phát hiện & Khắc phục chuẩn |
| :-: | :--- | :--- | :--- |
| **1** | **SQL Server Zero-Width Unicode Collation Bypass** | Chuỗi tên đăng nhập có chèn ký tự vô hình Zero-Width (`\u200B`) hoặc emoji bị SQL Server Collation bỏ qua khi so khớp, dẫn tới khớp nhầm dòng tài khoản `admin`. | Bộ `[Theory]` fuzzing Unicode bắt sống lỗ hổng này → khắc phục bằng kiểm tra ký tự điều khiển/vô hình + đối chiếu chặt `StringComparison.OrdinalIgnoreCase` ở tầng C#. |
| **2** | **Ký tự Null-byte (`\0`) trong hàm băm PBKDF2** | Chuỗi mật khẩu chứa ký tự `\0` có nguy cơ làm lệch xử lý chuỗi ở biên mã hóa và làm suy yếu độ an toàn dẫn xuất khóa PBKDF2. | Bài test biên `"Abcd1234\0"` (tái hiện trong `PasswordPolicyValidator`) bắt lỗi ngay → chặn triệt để `\0` từ cổng kiểm duyệt mật khẩu và dùng `Encoding.UTF8.GetBytes` nhất quán. |
| **3** | **Lỗi điều kiện `Timeout.InfiniteTimeSpan` ở Timer tự xóa Clipboard 30s** | Do hằng `Timeout.InfiniteTimeSpan` có giá trị **`-1ms`**, điều kiện kiểm tra `effectiveDelay < Timeout.InfiniteTimeSpan` luôn trả về `false` — khiến bộ đếm tự xóa API Key khỏi Clipboard sau 30 giây **không bao giờ được kích hoạt**. | Unit Test cô lập Timer phát hiện ngay trong vài mili-giây → sửa chuẩn thành `effectiveDelay > TimeSpan.Zero && effectiveDelay != Timeout.InfiniteTimeSpan`. |

---

## Phần 8 — Cẩm nang 4 bước đưa Unit Test vào một đồ án WinForms bất kỳ (trong 15 phút)

Phần này được thiết kế như tài liệu thực chiến giúp **bất kỳ nhóm sinh viên nào trong lớp** (Quản lý Bán hàng, Thư viện, Điểm sinh viên, Khách sạn, Phòng khám, Nhân sự...) đều có thể áp dụng ngay xUnit vào đồ án Windows của mình chỉ trong 15 phút.

### 8.1. Bước 1 — Nhận diện vùng cần test (Ma trận NÊN vs KHÔNG NÊN)

Không phải dòng code nào cũng cần viết Unit Test. Bí quyết để ít tốn công nhưng bắt được nhiều lỗi nhất là tập trung 100% nguồn lực vào **vùng có quy tắc nghiệp vụ và rủi ro tính toán**:

| Tiêu chí | NÊN viết Unit Test (Ưu tiên cao) | KHÔNG nên viết Unit Test (Tránh lãng phí) |
| :--- | :--- | :--- |
| **Nghiệp vụ tính toán** | Công thức tính tiền, thuế VAT, chiết khấu, tính điểm GPA, tiền lương, tiền phạt quá hạn, làm tròn `decimal`. | Vị trí tọa độ nút (`Location`, `Size`), màu sắc Control (`BackColor`), font chữ WinForms. |
| **Kiểm duyệt & Bảo mật** | Validate dữ liệu đầu vào (email, mật khẩu, SĐT, ngày hợp lệ), phân quyền RBAC (`Admin` vs `Staff`/`User`), khóa tài khoản sau `N` lần sai. | Lệnh hiển thị giao diện thuần túy (`MessageBox.Show`, `Form.ShowDialog`, binding `DataGridView`). |
| **Luồng trạng thái** | Chuyển trạng thái đơn hàng (`Pending → Paid → Cancelled`), kiểm tra tồn kho âm, kiểm tra hạn mức mượn sách. | Thuộc tính getter/setter tự động (`public string Name { get; set; }`) không chứa logic xử lý. |
| **Tầng dữ liệu** | Điều phối dịch vụ (`Service` gọi `IRepository` + `INotifier` bằng Mock `NSubstitute`). | Câu lệnh SQL thuần / Stored Procedure phức tạp (nên kiểm chứng bằng **Integration Test** với DB test riêng). |

### 8.2. Bước 2 — Refactor thực chiến: Trước vs Sau (Tách logic khỏi `btnThanhToan_Click`)

Hầu hết đồ án sinh viên khó viết Unit Test vì nhồi cả UI, công thức tính tiền và `SqlConnection` vào cùng một sự kiện nút bấm. Chỉ cần **tách 2 thành phần nhỏ** (`InvoiceCalculator` và `IInvoiceRepository`), bạn có thể kiểm thử tự động trong **20 ms**:

#### TRƯỚC — Code dính chặt WinForms & SQL (KHÔNG thể Unit Test)

```csharp
private void btnThanhToan_Click(object sender, EventArgs e)
{
    // ❌ Lỗi 1: Dùng double gây sai số tiền tệ; gắn chặt vào TextBox UI
    double subTotal = double.Parse(txtSubTotal.Text);
    double discountPct = double.Parse(txtDiscount.Text);
    double finalAmount = subTotal * (1 - discountPct / 100.0);

    // ❌ Lỗi 2: Mở kết nối SQL Server trực tiếp ngay trong sự kiện nút bấm
    using var conn = new SqlConnection("Server=.;Database=ShopDb;Trusted_Connection=True;");
    conn.Open();
    using var cmd = new SqlCommand("INSERT INTO Invoices(Total) VALUES (@t)", conn);
    cmd.Parameters.AddWithValue("@t", finalAmount);
    cmd.ExecuteNonQuery();

    MessageBox.Show($"Đã thanh toán: {finalAmount:N0} VNĐ");
}
```

#### SAU — Tách sạch Core + Interface (Chạy Unit Test trong 20 ms với xUnit + `NSubstitute`)

```csharp
// 1. Trong project *.Core (thuần C#, net10.0)
public interface IInvoiceRepository
{
    Task SaveInvoiceAsync(string orderId, decimal finalAmount, CancellationToken ct = default);
}

public sealed class InvoiceCalculator
{
    public decimal CalculateFinalAmount(decimal subTotal, decimal discountPercent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subTotal);
        if (discountPercent is < 0m or > 100m)
            throw new ArgumentOutOfRangeException(nameof(discountPercent));

        return Math.Round(subTotal * (1m - discountPercent / 100m), 2, MidpointRounding.AwayFromZero);
    }
}

public sealed class CheckoutService(InvoiceCalculator calculator, IInvoiceRepository repo)
{
    public async Task<decimal> CheckoutAsync(string orderId, decimal subTotal, decimal discountPercent)
    {
        decimal finalAmount = calculator.CalculateFinalAmount(subTotal, discountPercent);
        await repo.SaveInvoiceAsync(orderId, finalAmount);
        return finalAmount;
    }
}

// 2. Trong project *.Tests (xUnit + NSubstitute — chạy độc lập không cần SQL Server!)
[Fact]
public async Task CheckoutAsync_ValidDiscount10Percent_CalculatesAndSavesExactDecimal()
{
    // Arrange
    var repo = Substitute.For<IInvoiceRepository>();
    var service = new CheckoutService(new InvoiceCalculator(), repo);

    // Act
    decimal actual = await service.CheckoutAsync("ORD-01", 250_000m, 10m);

    // Assert
    actual.Should().Be(225_000m);
    await repo.Received(1).SaveInvoiceAsync("ORD-01", 225_000m, Arg.Any<CancellationToken>());
}
```

*(Lúc này `btnThanhToan_Click` chỉ còn 3 dòng: đọc số từ `TextBox`, gọi `await _checkoutService.CheckoutAsync(...)`, và hiện thông báo kết quả.)*

### 8.3. Bước 3 — Bảng 04 Mẫu Kịch bản Test áp dụng ngay cho các đề tài phổ biến trong lớp

| Nhóm đề tài đồ án | Lớp nghiệp vụ gợi ý | Các kịch bản kiểm thử biên cần viết ngay | Kỹ thuật xUnit khuyên dùng |
| :--- | :--- | :--- | :--- |
| **1. Quản lý Bán hàng / POS** | `OrderPriceCalculator`, `InventoryService` | • Tổng tiền `decimal` gồm thuế VAT & làm tròn.<br/>• Mã giảm giá biên: `0%`, `100%`, đơn hàng chưa đủ mức tối thiểu (`99.999đ` vs `100.000đ`), mã hết hạn.<br/>• Chặn xuất kho làm tồn kho âm (`stock = 5`, xuất `6` → ném ngoại lệ). | `[Theory]` + `[InlineData]` cho biên giảm giá; `NSubstitute` kiểm tra `SaveOrderAsync` không được gọi khi thiếu hàng. |
| **2. Quản lý Thư viện / Mượn trả** | `LateFeeCalculator`, `BorrowingService` | • Tiền phạt trễ hạn: trả đúng hạn (`0` ngày → `0đ`), trễ `1` ngày, trễ vượt trần tối đa (ví dụ trần `50.000đ`).<br/>• Chặn độc giả mượn vượt hạn mức tối đa (ví dụ đang giữ `5/5` cuốn).<br/>• Kiểm tra ngày trả nhỏ hơn ngày mượn → ném `ArgumentException`. | `[Theory]` + `[InlineData]` cho số ngày trễ `0, 1, 7, 30`; `[Fact]` kiểm tra ngoại lệ và Mock `IBorrowRepository`. |
| **3. Quản lý Sinh viên / Điểm số** | `GpaCalculator`, `AcademicStandingEvaluator` | • Tính GPA có trọng số số tín chỉ (tổng tín chỉ `= 0` phải xử lý an toàn, không chia cho 0).<br/>• Mốc biên xếp loại học lực: `4.99` (Kém/Yếu) vs `5.00` (Trung bình), `7.99` (Khá) vs `8.00` (Giỏi).<br/>• Điểm âm (`-0.1`) hoặc lớn hơn `10.0` (`10.1`) → ném `ArgumentOutOfRangeException`. | `[MemberData]` cho danh sách môn học nhiều tín chỉ; `[InlineData]` cho các mốc biên `4.99 / 5.00 / 7.99 / 8.00`. |
| **4. Đăng nhập / Phân quyền (Mọi đồ án đều có)** | `AuthService`, `PasswordPolicyValidator`, `RbacGuard` | • Khóa tài khoản đúng tại lần nhập sai thứ `N` (thử sai `4/5` chưa khóa, sai `5/5` tự khóa).<br/>• Chặn leo thang quyền: vai trò `User`/`Staff` gọi chức năng `Admin` → ném `UnauthorizedAccessException`.<br/>• Chính sách mật khẩu: `< 8` ký tự, thiếu chữ hoa/số, chứa khoảng trắng đầu/cuối hoặc `\0`. | `[InlineData]` cho mật khẩu & vai trò; `NSubstitute` giả lập `IUserRepository` kiểm chứng đếm số lần sai và không cấp phiên đăng nhập. |

### 8.4. Bước 4 — Checklist 06 sai lầm "chết người" sinh viên hay mắc khi viết Unit Test

| STT | Sai lầm phổ biến | Hậu quả thực tế khi bảo vệ đồ án | Cách khắc phục chuẩn |
| :-: | :--- | :--- | :--- |
| **1** | **Dùng `double` / `float` tính tiền tệ hoặc điểm số** | Lệch số thập phân (`0.1 + 0.2 = 0.30000000000000004`), so sánh bằng (`Assert.Equal`) thất bại bất ngờ. | Bắt buộc dùng `decimal` + `Math.Round(..., MidpointRounding.AwayFromZero)` cho mọi phép tính tài chính. |
| **2** | **Gọi SQL Server thật trong Unit Test** | Test chạy chậm, phụ thuộc máy cài đúng chuỗi kết nối, làm rác dữ liệu thật và hỏng ngay trên GitHub Actions CI. | Trừu tượng hóa truy cập dữ liệu qua `I*Repository` và thay bằng `Substitute.For<I*Repository>()` trong Unit Test. |
| **3** | **Viết 1 hàm test kiểm tra 5 kịch bản cùng lúc** | Khi test đỏ không biết lỗi nằm ở công thức, bước lưu DB hay bước gửi cảnh báo; khó bảo trì. | Mỗi test chỉ kiểm chứng **1 hành vi / 1 kịch bản cụ thể** theo đúng mẫu AAA và đặt tên `Method_Scenario_ExpectedResult`. |
| **4** | **Chỉ test trường hợp đẹp ("happy path"), quên giá trị biên** | Bỏ sót lỗi lệch dấu `>=` / `>`, chia cho `0`, chuỗi `null`/rỗng, số âm hoặc ký tự đặc biệt (`\0`, Zero-Width). | Luôn test đủ 3 điểm quanh mỗi ngưỡng: `biên - 1`, `đúng biên`, `biên + 1` cùng các trường hợp `null`/âm. |
| **5** | **Dùng biến `static` lưu trạng thái chung giữa các test** | Gây *flaky test* (chạy riêng thì xanh, chạy cả bộ song song trong xUnit lại báo đỏ ngẫu nhiên). | Tận dụng cơ chế tạo instance mới mỗi test của xUnit; tài nguyên dùng chung chỉ đặt ở `IClassFixture` dạng chỉ đọc. |
| **6** | **Chạy lấy thành tích Coverage cao nhưng thiếu `Assert` chất lượng** | Báo cáo Coverage đạt 95–100% nhưng không có khẳng định chặt (hoặc bỏ quên kiểm tra tham số ngoại lệ/Mock), lỗi vẫn lọt qua. | Mỗi test phải khẳng định rõ giá trị trả về, tên tham số ngoại lệ (`WithParameterName`) và số lần gọi Mock (`Received(1)` / `DidNotReceive`). |

---

## Phần 9 — Phiếu Tự Kiểm Đánh giá Chất lượng Kiểm thử cho Nhóm Đồ án (QA Readiness Scorecard)

Trước ngày nộp hoặc bảo vệ đồ án môn học, các nhóm có thể dùng bảng chấm điểm **10 tiêu chí định lượng (thang 100 điểm)** dưới đây để tự rà soát mức độ sẵn sàng về chất lượng phần mềm:

| STT | Tiêu chí đánh giá chất lượng kiểm thử | Cách kiểm chứng nhanh | Điểm | Tự chấm |
| :-: | :--- | :--- | :-: | :-: |
| **1** | **Biên dịch sạch Release (0 Errors, 0 Warnings)** | Chạy `dotnet build -c Release` không phát sinh cảnh báo biên dịch hay analyzer. | 10 | `[  ]` |
| **2** | **Tách 100% logic nghiệp vụ lõi khỏi Form WinForms** | Các công thức, validate và quy tắc xử lý nằm trong thư viện `*.Core`, không nằm trong `Button_Click`. | 10 | `[  ]` |
| **3** | **Độ chính xác kiểu `decimal` cho mọi phép tính tiền tệ** | Không dùng `float`/`double` cho giá, thuế, chiết khấu, ngân sách; có test kiểm chứng làm tròn. | 10 | `[  ]` |
| **4** | **Quy ước đặt tên & cấu trúc AAA nhất quán** | Toàn bộ test tuân thủ `Method_Scenario_ExpectedResult` và phân tách rõ Arrange – Act – Assert. | 10 | `[  ]` |
| **5** | **Phủ đầy đủ giá trị biên & ngoại lệ bằng `[Theory]`** | Có kiểm thử các điểm biên (`0`, âm, `null`, rỗng, `-1 / == / +1` quanh ngưỡng) với `[InlineData]`/`[MemberData]`. | 10 | `[  ]` |
| **6** | **Cô lập hoàn toàn CSDL & dịch vụ ngoài bằng Mock** | Không mở `SqlConnection` hay gọi API thật trong Unit Test; dùng Interface + `NSubstitute` kiểm chứng tương tác. | 10 | `[  ]` |
| **7** | **Tốc độ & tính độc lập 100% (Chạy offline không flaky)** | Chạy `dotnet test` liên tiếp 3 lần không cần Internet/SQL Server đều Pass 100% trong vài giây. | 10 | `[  ]` |
| **8** | **Line Coverage tầng nghiệp vụ lõi đạt `>= 80%`** | Đo bằng `coverlet.collector` + `reportgenerator`; các lớp tính toán trọng yếu ưu tiên đạt `>= 90%`. | 10 | `[  ]` |
| **9** | **Tự động hóa CI trên GitHub Actions** | Có workflow `.github/workflows/*.yml` tự build & chạy `dotnet test` xanh trên mỗi lần `push` / Pull Request. | 10 | `[  ]` |
| **10** | **Kiểm chứng thực chiến bằng ít nhất 1 kịch bản Red → Green** | Thử tạo 1 lỗi biên nhỏ trong code chính và xác nhận bộ test lập tức bắt sống báo RED trước khi khôi phục. | 10 | `[  ]` |
| | **TỔNG ĐIỂM SẴN SÀNG BẢO VỆ ĐỒ ÁN** | | **100** | **___ / 100** |

### Thang xếp loại khuyến nghị
- **85 – 100 điểm (Xuất sắc — Sẵn sàng bảo vệ):** Bộ kiểm thử đạt chuẩn kỹ nghệ, tự tin trình diễn Live Demo Red–Green và báo cáo Coverage trước hội đồng.
- **70 – 84 điểm (Đạt chuẩn):** Nền tảng kiểm thử tốt; nên bổ sung thêm GitHub Actions CI hoặc phủ thêm vài test biên còn thiếu.
- **Dưới 70 điểm (Cần củng cố):** Ưu tiên tách ngay công thức nghiệp vụ ra khỏi Form WinForms, thay `double` bằng `decimal` và bổ sung test cho giá trị biên trước ngày bảo vệ.

---

### Tự thực hành ngay tại nhà trong 3 dòng lệnh

```powershell
git clone https://github.com/vohthanh613-prog/xunit-csharp-dotnet-demo.git
cd xunit-csharp-dotnet-demo
dotnet test XUnitDemo.sln -c Release --verbosity normal
```
