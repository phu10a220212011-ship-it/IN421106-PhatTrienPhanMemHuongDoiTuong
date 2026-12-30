
namespace EduHub.Ch01.Domain;

/// <summary>
/// Hình thức điểm danh.
/// </summary>
public enum CheckInMethod
{
    QRCode,
    Manual
}

/// <summary>
/// Đại diện cho thông tin điểm danh.
/// </summary>
public class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public CheckInMethod Method { get; private set; }

    private CheckIn()
    {
    }

    /// <summary>
    /// Tạo bản ghi điểm danh.
    /// </summary>
    public static CheckIn Create(
        Guid registrationId,
        CheckInMethod method)
    {
        if (registrationId == Guid.Empty)
            throw new ArgumentException("RegistrationId không hợp lệ.");

        if (!Enum.IsDefined(method))
            throw new ArgumentException("Hình thức điểm danh không hợp lệ.");

        return new CheckIn
        {
            Id = Guid.NewGuid(),
            RegistrationId = registrationId,
            CheckedInAt = DateTime.Now,
            Method = method
        };
    }

    /// <summary>
    /// Hiển thị thông tin điểm danh.
    /// </summary>
    public string Summary()
    {
        return $"Điểm danh lúc {CheckedInAt:dd/MM/yyyy HH:mm}, hình thức: {Method}";
    }
}
