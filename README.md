# EnglishLearning API (backend base)

Bộ khung backend ASP.NET Core (.NET 8) cho website học/dạy tiếng Anh, tách từ kiến trúc của dự án cũ và đã bỏ toàn bộ nghiệp vụ họp/phòng họp.

## Cấu trúc

| Project | Vai trò |
|---|---|
| `EnglishLearning.Api` | Controller, Program.cs (JWT, Swagger, Serilog, CORS, health check) |
| `EnglishLearning.Application` | Command / Query / Handler (MediatR, CQRS), DTO, validation (FluentValidation) |
| `EnglishLearning.Domain` | Entity, cấu hình EF Core, interface repository |
| `EnglishLearning.Infrastructure` | `AppDbContext` (EF Core + SQL Server), repository, event store, Redis, RabbitMQ (MassTransit), Consul |
| `EnglishLearning.Core` | Thư viện dùng chung: base Entity, IRepository, UnitOfWork, mediator, exception filter, phân trang/lọc, idempotent API, distributed lock, Telegram log sink |

Mỗi project tự đăng ký DI qua class `StartupApplication : IStartupApplication`, được `StartupBase` tìm và chạy tự động.

## Chạy thử

1. Cài .NET 8 SDK và SQL Server.
2. Copy `src/EnglishLearning.Api/appsettings.Development.example.json` thành `appsettings.Development.json`, điền connection string và `Jwt:Key` (file này đã nằm trong `.gitignore`).
3. Tạo database (ví dụ dùng EF migrations):
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add Init -p src/EnglishLearning.Infrastructure -s src/EnglishLearning.Api -c AppDbContext
   dotnet ef database update -p src/EnglishLearning.Infrastructure -s src/EnglishLearning.Api -c AppDbContext
   ```
   Bảng `StoredEvent` (event store) cần tạo trong database của `EventStoreConnection`.
4. `dotnet run --project src/EnglishLearning.Api` rồi mở http://localhost:5080/swagger

Redis, RabbitMQ và Consul đều là tuỳ chọn: để trống `Redis:Server`, `RabbitConfig:RabbitEnabled=false`, `ConsulOptions:ConsulAddress` rỗng thì app vẫn chạy. Lưu ý thuộc tính `[Idempotent]` chỉ dùng được khi đã cấu hình Redis.

## Thêm một tính năng mới (theo mẫu Topic)

1. Domain: `Models/Xxx.cs` (kế thừa `Entity, IAggregateRoot`), `Models/Configurations/XxxConfiguration.cs`, `Interfaces/IXxxRepository.cs`
2. Infrastructure: `Repository/XxxRepository.cs` (kế thừa `BaseRepository<Xxx>`), thêm `DbSet<Xxx>` vào `AppDbContext`, đăng ký repository trong `StartupApplication`
3. Application: `Commands/Xxx/*Command.cs`, `Queries/Xxx/*Query.cs`, `Dtos/XxxDto.cs`
4. Api: `Controllers/XxxController.cs` (kế thừa `BaseController`), `ViewModels/Xxx/*Request.cs`
