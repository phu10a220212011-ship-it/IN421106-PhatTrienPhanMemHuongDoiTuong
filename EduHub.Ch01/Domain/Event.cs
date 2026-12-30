
namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho một sự kiện.
/// </summary>
public class Event
{
    public Guid Id { get; private set; }
    public Guid ClubId { get; private set; }
    public string Title { get; private set; }
    public DateTime Date { get; private set; }
    public int Capacity { get; private set; }
    public bool IsOnline { get; private set; }

    private Event()
    {
        Title = string.Empty;
    }

    /// <summary>
    /// Tạo sự kiện mới.
    /// </summary>
    public static Event Create(
        Guid clubId,
        string title,
        DateTime date,
        int capacity,
        bool isOnline)
    {
        if (clubId == Guid.Empty)
            throw new ArgumentException("ClubId không hợp lệ.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tên sự kiện không được để trống.");

        if (capacity <= 0)
            throw new ArgumentException("Sức chứa phải lớn hơn 0.");

        return new Event
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Title = title,
            Date = date,
            Capacity = capacity,
            IsOnline = isOnline
        };
    }

    /// <summary>
    /// Kiểm tra sự kiện còn chỗ hay không.
    /// </summary>
    public bool HasCapacity(int registeredCount)
    {
        return registeredCount >= 0 && registeredCount < Capacity;
    }
}
