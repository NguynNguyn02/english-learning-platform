using EnglishLearning.Core.Domain;

namespace EnglishLearning.Domain.Models;

/// <summary>
/// Entity mẫu: chủ đề từ vựng (ví dụ "Animals", "Travel").
/// Copy cấu trúc này khi thêm entity mới.
/// </summary>
public class Topic : Entity, IAggregateRoot
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedDate { get; set; }

    public Guid? CreatedBy { get; set; }
}
