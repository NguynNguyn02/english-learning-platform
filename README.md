# English Learning Platform

Website học và dạy tiếng Anh dành cho **học sinh** và **giáo viên**.

> Trạng thái: đã có khung backend C#; frontend Vue chưa tạo. Phần frontend, AI và thông báo bên dưới là **đề xuất**, chưa chốt.

## Tính năng chính

### Học sinh
- Học từ vựng theo bài ngắn, kiểu Duolingo: flashcard, chọn nghĩa, nghe và chọn, ghép cặp, điền từ.
- Lặp lại ngắt quãng (spaced repetition) để ôn từ sắp quên.
- Chuỗi ngày học (streak), điểm kinh nghiệm (XP), cấp độ.
- Nhận đề kiểm tra từ giáo viên, làm bài và xem kết quả.

### Giáo viên
1. **Upload tài liệu** (PDF, DOCX, ảnh chụp đề).
2. **AI đọc tài liệu** và trả về dữ liệu bài làm có cấu trúc (câu hỏi, các lựa chọn, đáp án gợi ý).
3. Giáo viên **xem lại, chỉnh sửa và tích chọn đáp án đúng** để tạo thành đề.
4. **Gửi đề** cho lớp hoặc từng học sinh (kèm hạn nộp).
5. Khi học sinh nộp bài, hệ thống **chấm điểm tự động** và **thông báo điểm** cho giáo viên qua **Zalo, Facebook Messenger, Telegram**.

## Luồng tạo đề

```
Upload tài liệu ─▶ Trích xuất văn bản (PDF/DOCX/OCR)
               ─▶ AI chuyển thành JSON câu hỏi (theo schema)
               ─▶ Giáo viên duyệt + tích đáp án đúng
               ─▶ Lưu đề ─▶ Giao cho lớp
               ─▶ Học sinh làm bài ─▶ Chấm tự động
               ─▶ Gửi thông báo điểm (Zalo / FB / Telegram)
```

Xem schema dữ liệu đề tại [docs/exercise-schema.md](docs/exercise-schema.md).

## Công nghệ

| Phần | Công nghệ | Ghi chú |
|---|---|---|
| Backend | **C# / ASP.NET Core Web API (.NET 8)** | Đã có khung trong `backend/`, xem [backend/README.md](backend/README.md) |
| Kiến trúc backend | CQRS với MediatR, FluentValidation, Repository + UnitOfWork | Theo mẫu dự án cũ |
| ORM + CSDL | Entity Framework Core + SQL Server | |
| Đăng nhập | JWT | Phân quyền giáo viên / học sinh |
| Việc nền, hàng đợi | RabbitMQ (MassTransit), Redis | Tuỳ chọn khi dev; dùng cho xử lý AI, chấm điểm, gửi thông báo |
| Frontend | **Vue 3 + Vite + TypeScript** (chưa tạo) | Pinia, Vue Router |
| UI | Tailwind CSS | Giao diện học kiểu game |
| Lưu file | Ổ đĩa local khi dev, S3 / Cloudflare R2 khi chạy thật | Tài liệu giáo viên upload |
| AI đọc tài liệu | Claude API (đọc trực tiếp PDF/ảnh, xuất JSON theo schema) | Gọi từ backend |
| Thông báo | Zalo OA API, Facebook Messenger Platform, Telegram Bot API | Gọi từ backend |

## Cấu trúc thư mục

```
backend/                            ASP.NET Core (.NET 8), đã có khung
  EnglishLearning.sln
  src/
    EnglishLearning.Api/            Controller, Program.cs
    EnglishLearning.Application/    Command / Query / Handler, DTO
    EnglishLearning.Domain/         Entity, cấu hình EF Core
    EnglishLearning.Infrastructure/ DbContext, repository, Redis, RabbitMQ
    EnglishLearning.Core/           Thư viện dùng chung
frontend/                           Vue 3 (sẽ tạo)
  src/
    views/student/                  Học từ vựng, làm bài
    views/teacher/                  Upload tài liệu, duyệt đề, giao bài, xem điểm
    components/  stores/  router/  api/
docs/                               Tài liệu thiết kế
```

Cách chạy backend và thêm tính năng mới: xem [backend/README.md](backend/README.md).

### Mô hình dữ liệu chính (phác thảo)
- `User` (role: TEACHER | STUDENT), `Class`, `Enrollment`
- `VocabDeck`, `VocabWord`, `StudentWordProgress` (cho spaced repetition)
- `Document` (file giáo viên upload), `Exercise`, `Question`, `Choice`
- `Assignment` (đề giao cho lớp, hạn nộp), `Submission`, `Answer`
- `NotificationChannel` (kênh Zalo/FB/Telegram của giáo viên), `NotificationLog`

## Lưu ý về kênh thông báo
- **Telegram**: dễ nhất, chỉ cần tạo bot và giáo viên bấm Start để lấy `chat_id`.
- **Facebook Messenger**: cần Facebook Page + app được duyệt quyền gửi tin; chỉ nhắn được trong khung 24 giờ sau khi người dùng nhắn cho Page, ngoài khung cần message tag phù hợp.
- **Zalo**: cần Zalo Official Account (OA); gửi tin chủ động thường qua Zalo ZNS (có phí, cần duyệt mẫu tin).

Gợi ý: làm Telegram trước, sau đó Zalo và Messenger.

## Lộ trình gợi ý
1. **MVP**: đăng nhập, lớp học, upload tài liệu, AI tạo câu hỏi, giáo viên duyệt đề, học sinh làm bài, chấm điểm, thông báo Telegram.
2. Học từ vựng kiểu Duolingo: bộ từ, bài học, spaced repetition, streak.
3. Thêm Zalo và Facebook Messenger.
4. Báo cáo tiến độ lớp, ứng dụng di động (PWA).

## Bảo mật
Không commit khoá API hay token.
- Backend: copy `appsettings.Development.example.json` thành `appsettings.Development.json` (đã nằm trong `.gitignore`) hoặc dùng `dotnet user-secrets`.
- Frontend: dùng file `.env.local` (đã nằm trong `.gitignore`), xem mẫu ở `.env.example`.
- Repo đang để **public**: kiểm tra kỹ trước mỗi lần commit.
