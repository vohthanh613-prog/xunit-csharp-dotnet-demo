# BỘ 15 CÂU HỎI Q&A PHẢN BIỆN DỰ KIẾN
## CHUYÊN ĐỀ 10: UNIT TEST TRONG C# / .NET 10 VỚI XUNIT (NHÓM 3 — HUTECH)

> **Hướng dẫn sử dụng khi phản biện trên lớp:** Trả lời ngắn gọn trong **30–45 giây/câu**, đi thẳng vào ý chính trước rồi dẫn chứng ngay bằng tên lớp/tệp thực tế trong `XUnitDemo.sln` hoặc đồ án `AiApiCostManager`.

### Bảng phân công trực trả lời nhanh

| Thành viên | MSSV | Các câu hỏi phụ trách chính |
| :--- | :---: | :--- |
| **Huỳnh Hải Đăng** | `24800600221` | Câu 5, 6, 8, 9 (Kiến trúc 3 lớp, AAA, `decimal`, `AwesomeAssertions`, Unit vs Integration) |
| **Châu Hoàng Tuấn** | `24800601031` | Câu 1, 10, 15 (`[Fact]` vs `[Theory]`, mẹo `decimal` trong `[InlineData]`, chống flaky test) |
| **Nguyễn Tấn Lộc** | `24800600569` | Câu 2, 3, 4, 11, 12 (Vòng đời xUnit, Fixture, Stub vs Mock, `private method`, `async/Task`) |
| **Võ Hoàng Thành** | `24800600901` | Câu 7, 13, 14 (Code Coverage, GitHub Actions CI, Case Study lỗi thực tế `AiApiCostManager`) |

---

### Câu 1: `[Fact]` khác gì `[Theory]`? Khi nào nên dùng `[InlineData]`, `[MemberData]` hay `[ClassData]`?
- **Phụ trách:** Châu Hoàng Tuấn
- **Trả lời trọng tâm:**
  - **`[Fact]`** dùng cho kịch bản cố định, không nhận tham số — luôn đúng trong đúng 1 điều kiện (ví dụ `CalculateTurnCost_AllZeroTokens_ReturnsZero` trong `01_FactAndAaaTests.cs`).
  - **`[Theory]`** dùng cho kiểm thử hướng dữ liệu (*Data-Driven*): viết 1 hàm test nhưng chạy lặp trên nhiều bộ tham số khác nhau:
    - **`[InlineData]`**: dữ liệu nhỏ, kiểu nguyên thủy (`string`, `int`, `enum`, `bool`) đặt ngay trên đầu hàm (test biên `79.99%` / `80.00%` / `99.99%` / `100.00%`).
    - **`[MemberData]`**: dữ liệu phức tạp, chứa trực tiếp `decimal` hoặc sinh động từ phương thức/property `static` (`CacheThresholdMatrixData`).
    - **`[ClassData]`**: bộ dữ liệu lớn cần đóng gói thành lớp riêng (`CostScenarioTestData`) để tái sử dụng cho nhiều lớp test khác nhau.

---

### Câu 2: Vì sao xUnit bỏ `[SetUp]` và `[TearDown]` như ở NUnit / MSTest?
- **Phụ trách:** Nguyễn Tấn Lộc
- **Trả lời trọng tâm:**
  - Nhóm tác giả xUnit cố ý bỏ `[SetUp]`/`[TearDown]` vì ở NUnit/MSTest nhiều test dùng chung một instance class dễ dẫn tới lỗi **rò rỉ trạng thái ngầm** (*Shared Mutable State*) — test chạy trước làm biến đổi trường dữ liệu khiến test chạy sau bị fail oan.
  - Thay vào đó, xUnit tận dụng sẵn cơ chế hướng đối tượng của C#: **tạo một instance mới hoàn toàn cho từng test method** (chạy `Constructor` trước test và `IDisposable.Dispose()` sau test), giúp mọi bài kiểm thử độc lập 100% và chạy song song an toàn. Điều này được chứng minh trực tiếp trong `03_LifecycleAndFixtureTests.cs`.

---

### Câu 3: `IClassFixture<T>` khác gì `ICollectionFixture<T>`?
- **Phụ trách:** Nguyễn Tấn Lộc
- **Trả lời trọng tâm:**
  - **`IClassFixture<T>`** chia sẻ **1 instance dùng chung** của tài nguyên khởi tạo nặng (như `PricingCatalogFixture`) cho tất cả các test nằm **trong cùng 1 test class** — khởi tạo 1 lần trước test đầu tiên và `Dispose` sau test cuối cùng của class đó.
  - **`ICollectionFixture<T>`** (kết hợp `[CollectionDefinition]` và `[Collection]`) chia sẻ **1 instance dùng chung giữa nhiều test class khác nhau** (thường dùng khi nhiều class cần chia sẻ chung một TestServer hoặc container cơ sở dữ liệu trong Integration Test).

---

### Câu 4: Stub khác Mock ở điểm nào khi dùng `NSubstitute`?
- **Phụ trách:** Nguyễn Tấn Lộc
- **Trả lời trọng tâm:**
  - **Stub** đóng vai trò **cung cấp đầu vào giả lập** để dẫn luồng thực thi của đối tượng đang test (SUT), ví dụ `_repository.GetMonthlySpendAsync(...).Returns(80.00m)` hoặc `.ThrowsAsync(...)`. Với Stub, ta kiểm chứng *giá trị trả về / trạng thái đầu ra*.
  - **Mock** đóng vai trò **kiểm chứng hành vi tương tác** của SUT với phụ thuộc bên ngoài, ví dụ `await _notifier.Received(1).NotifyAsync(...)` hoặc `DidNotReceiveWithAnyArgs()`. Trong `NSubstitute`, cùng đối tượng `Substitute.For<T>()` có thể đảm nhận vai trò Stub ở bước Arrange và Mock ở bước Assert (`04_MockingWithNSubstituteTests.cs`).

---

### Câu 5: Tại sao nhóm chọn `AwesomeAssertions` thay vì `FluentAssertions v8+`?
- **Phụ trách:** Huỳnh Hải Đăng
- **Trả lời trọng tâm:**
  - Từ phiên bản **v8.0**, `FluentAssertions` đã chuyển sang mô hình giấy phép thương mại trả phí (Xceed) cho doanh nghiệp.
  - **`AwesomeAssertions`** là nhánh mã nguồn mở do cộng đồng .NET tách ra từ v7 dưới giấy phép **Apache 2.0** hoàn toàn miễn phí cho cả học thuật lẫn sản phẩm thương mại, giữ nguyên 100% cú pháp đọc tự nhiên `.Should().Be(...)` / `.Should().Throw<T>()` và hỗ trợ trực tiếp .NET 10.

---

### Câu 6: Tại sao không nên viết thẳng logic nghiệp vụ vào `btnCalculate_Click` của WinForms?
- **Phụ trách:** Huỳnh Hải Đăng
- **Trả lời trọng tâm:**
  - Nếu nhồi công thức tính tiền hoặc câu lệnh SQL vào `Button_Click`, logic bị trói chặt với `TextBox`, `MessageBox` và luồng giao diện đơn luồng (STA) của Windows — hậu quả là **không thể gọi tự động từ xUnit**, mỗi lần sửa phải bấm tay lại toàn bộ màn hình và **không thể chạy CI trên Linux (`ubuntu-latest`)**.
  - Khi tách sang thư viện thuần `FinOpsDemo.Core` (`net10.0`), tầng UI chỉ gọi hàm dịch vụ, còn toàn bộ nghiệp vụ được kiểm thử tự động 53/53 test chỉ trong chưa tới 0,3 giây.

---

### Câu 7: Code Coverage đạt 100% có đảm bảo phần mềm 0 bug không?
- **Phụ trách:** Võ Hoàng Thành
- **Trả lời trọng tâm:**
  - **Không.** Code Coverage chỉ đo xem *dòng lệnh hoặc nhánh điều kiện đã từng được đi qua hay chưa*, chứ không chứng minh *logic nghiệp vụ hay bộ khẳng định (Assertion) đã đúng hết mọi trường hợp biên*.
  - Ví dụ: nếu viết một test chạy qua hết 100% dòng lệnh của `CostCalculator` nhưng quên `Assert` hoặc không kiểm tra mốc biên `MinCacheTokens - 1`, Coverage vẫn cao nhưng lỗi vẫn lọt qua. Do đó, nhóm coi Coverage (**97,3% Line / 90,3% Branch**) là **công cụ phát hiện điểm mù chưa test**, kết hợp với phân tích giá trị biên và Mutation/Red-Green để đảm bảo chất lượng thực chất.

---

### Câu 8: Unit Test khác gì Integration Test? Khi nào cần cả hai?
- **Phụ trách:** Huỳnh Hải Đăng
- **Trả lời trọng tâm:**
  - **Unit Test** kiểm tra **từng đơn vị logic nhỏ nhất** (1 phương thức/class trong `FinOpsDemo.Core`), cô lập hoàn toàn khỏi DB/mạng bằng Mock, chạy cực nhanh (vài trăm mili-giây) và chỉ ra chính xác dòng code lỗi.
  - **Integration Test** kiểm tra **sự phối hợp thực tế giữa nhiều tầng** (ví dụ kết nối SQL Server thật, đọc/ghi file, gọi API).
  - Trong thực tế cần cả hai theo mô hình **Kim tự tháp kiểm thử (Test Pyramid)**: nền đáy rộng là hàng trăm Unit Test chạy liên tục sau mỗi lần lưu code, còn tầng trên là lượng vừa đủ Integration Test kiểm chứng ghép nối hệ thống.

---

### Câu 9: Tại sao tính tiền trong C# bắt buộc dùng `decimal` thay vì `double` hay `float`?
- **Phụ trách:** Huỳnh Hải Đăng
- **Trả lời trọng tâm:**
  - `double` và `float` biểu diễn số theo hệ nhị phân dấu phẩy động chuẩn **IEEE-754**, nên những số thập phân đơn giản như `0.1` hay `0.2` không biểu diễn chính xác tuyệt đối được — dẫn đến `0.1d + 0.2d == 0.30000000000000004` gây lệch hóa đơn khi cộng dồn hàng triệu lượt gọi API.
  - Kiểu **`decimal`** dùng biểu diễn hệ thập phân 128-bit (độ chính xác 28–29 chữ số có nghĩa), kết hợp `Math.Round(..., 6, MidpointRounding.AwayFromZero)` trong `CostCalculator` đảm bảo tính tiền khớp từng phần triệu USD (được chứng minh ở `01_FactAndAaaTests.cs`).

---

### Câu 10: Khi `[InlineData]` không nhận trực tiếp hằng `decimal` thì xử lý thế nào cho sạch?
- **Phụ trách:** Châu Hoàng Tuấn
- **Trả lời trọng tâm:**
  - Vì đặc tả metadata của .NET Attribute không hỗ trợ `decimal` compile-time (báo lỗi CS0182), có **2 cách xử lý sạch**:
    1. Nếu vẫn muốn dùng `[InlineData]` ngắn gọn: truyền chuỗi `"79.99"` rồi dùng `decimal.Parse(text, CultureInfo.InvariantCulture)` — tránh tuyệt đối sai số ép kiểu từ `double` và không bị lỗi dấu phẩy `,` theo ngôn ngữ máy (như nhóm áp dụng cho `BudgetAlertEvaluator`).
    2. Nếu dữ liệu nhiều cột `decimal`: chuyển sang `[MemberData]` hoặc `[ClassData]` vì phương thức C# bình thường cho phép trả trực tiếp kiểu `decimal` (`3.00m`, `0.003069m`).

---

### Câu 11: Có nên viết Unit Test trực tiếp cho `private method` không?
- **Phụ trách:** Nguyễn Tấn Lộc
- **Trả lời trọng tâm:**
  - **Không nên.** `private method` là chi tiết cài đặt nội bộ; nếu test trực tiếp (bằng Reflection hoặc đổi sang `public` chỉ để test), bộ test sẽ bị vỡ liên tục mỗi khi tái cấu trúc (refactor) bên trong dù hành vi bên ngoài không đổi.
  - Nguyên tắc chuẩn là **kiểm thử qua giao diện `public`** (hợp đồng hành vi của lớp). Nếu một `private method` quá phức tạp và nhiều nhánh nghiệp vụ cần kiểm thử riêng, đó là dấu hiệu (code smell) nên tách nó thành một lớp dịch vụ độc lập có trách nhiệm rõ ràng — giống cách nhóm tách `CostCalculator` và `BudgetAlertEvaluator` ra khỏi `BudgetMonitoringService`.

---

### Câu 12: Làm sao kiểm thử hàm bất đồng bộ `async` / `Task` và ngoại lệ bất đồng bộ trong xUnit?
- **Phụ trách:** Nguyễn Tấn Lộc
- **Trả lời trọng tâm:**
  - Trong xUnit, chỉ cần khai báo phương thức test là **`public async Task ...()`** (tuyệt đối không dùng `async void` vì runner không thể bắt được ngoại lệ hay chờ hoàn tất) và dùng `await` bình thường.
  - Để kiểm thử ngoại lệ của hàm `async`, dùng **`await Assert.ThrowsAsync<TException>(...)`** hoặc với `AwesomeAssertions` dùng `Func<Task> act = () => _service.RecordUsageAndCheckAsync(...); await act.Should().ThrowAsync<InvalidOperationException>();` như trong `04_MockingWithNSubstituteTests.cs`.

---

### Câu 13: GitHub Actions CI giúp ích cụ thể gì cho một nhóm 4 sinh viên làm đồ án?
- **Phụ trách:** Võ Hoàng Thành
- **Trả lời trọng tâm:**
  - Xóa bỏ triệt để câu kinh điển *"trên máy em vẫn chạy được mà!"* vì mọi Pull Request / commit đẩy lên nhánh `main` đều được biên dịch và chạy toàn bộ xUnit trên máy chủ Linux sạch (`ubuntu-latest`).
  - Bảo vệ nhánh `main`: nếu một thành viên vô tình sửa lệch công thức làm gãy test của bạn khác, GitHub Actions lập tức báo **đỏ** trước khi gộp code.
  - Tự động lưu trữ báo cáo `.trx` và `coverage.cobertura.xml` dưới dạng Artifact giúp giảng viên và cả nhóm kiểm chứng lịch sử chất lượng minh bạch.

---

### Câu 14: Hãy kể lại 1 lỗi thực tế mà Unit Test đã "cứu" đồ án `AiApiCostManager` của nhóm?
- **Phụ trách:** Võ Hoàng Thành
- **Trả lời trọng tâm:**
  - Nhóm có tới 3 lỗi thực tế được 733 bài test của `AiApiCostManager` bắt sống, trong đó ấn tượng nhất là **lỗi điều kiện `Timeout.InfiniteTimeSpan` ở Timer tự xóa Clipboard sau 30 giây** (và lỗi **ký tự null-byte `\0` trong PBKDF2** / **SQL Zero-Width Unicode bypass**):
  - Khi người dùng sao chép API Key nhạy cảm, phần mềm đặt lịch xóa Clipboard sau 30s bằng one-shot timer (`period = Timeout.InfiniteTimeSpan`). Nhờ viết Unit Test kiểm chứng điều kiện reset và tham số Timer khi sao chép liên tiếp, nhóm phát hiện sớm lỗi khiến Timer không hủy/đặt lại đúng chu kỳ 30s — vừa tránh rò rỉ API Key trên Clipboard, vừa kiểm chứng tức thì trong vài mili-giây thay vì phải ngồi canh đồng hồ thủ công 30 giây mỗi lần sửa code.

---

### Câu 15: Khi bộ test lớn dần (như 733 tests của đồ án), làm sao giữ test luôn chạy nhanh và tránh "flaky test" (lúc pass lúc fail)?
- **Phụ trách:** Châu Hoàng Tuấn *(hỗ trợ: Võ Hoàng Thành)*
- **Trả lời trọng tâm:**
  - **Giữ tốc độ nhanh (< vài giây):** Không gọi SQL Server, file hệ thống thật hay `Thread.Sleep` trong Unit Test; cô lập I/O bằng `NSubstitute` và dùng `IClassFixture` cho dữ liệu khởi tạo nặng chỉ đọc.
  - **Chống flaky test (chập chờn):**
    1. Không phụ thuộc thứ tự chạy test (nhờ cơ chế tạo instance mới mỗi test của xUnit).
    2. Không phụ thuộc múi giờ/ngôn ngữ hệ điều hành (truyền `DateTimeOffset` cố định và dùng `CultureInfo.InvariantCulture`).
    3. Không chia sẻ biến `static` có thể thay đổi giữa các test vì xUnit mặc định chạy song song các test class.
