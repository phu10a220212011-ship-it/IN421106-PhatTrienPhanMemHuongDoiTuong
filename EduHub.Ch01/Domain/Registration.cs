
namespace EduHub.Ch01.Domain;

/// <summary>
/// Trạng thái đăng ký sự kiện.
/// </summary>
public enum RegistrationStatus
{
    Pending,
    Confirmed,
    Cancelled
}

/// <summary>
/// Đại diện cho phiếu đăng ký sự kiện.
/// </summary>
public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public RegistrationStatus Status { get; private set; }

    private Registration()
    {
    }

    /// <summary>
    /// Tạo phiếu đăng ký mới.
    /// </summary>
    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("MemberId không hợp lệ.");

        if (eventId == Guid.Empty)
            throw new ArgumentException("EventId không hợp lệ.");

        return new Registration
        {
            Id = Guid.NewGuid(),
            MemberId = memberId,
            EventId = eventId,
            RegisteredAt = DateTime.Now,
            Status = RegistrationStatus.Pending
        };
    }

    /// <summary>
    /// Xác nhận đăng ký.
    /// </summary>
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException(
                "Chỉ được xác nhận phiếu đang chờ.");

        Status = RegistrationStatus.Confirmed;
    }

    /// <summary>
    /// Hủy đăng ký.
    /// </summary>
    public void Cancel()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException(
                "Chỉ được hủy phiếu đang chờ.");

        Status = RegistrationStatus.Cancelled;
    }
}
