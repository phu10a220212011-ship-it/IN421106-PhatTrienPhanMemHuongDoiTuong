namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho thành viên sinh viên.
/// </summary>
public class Member
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string StudentCode { get; private set; }
    public DateTime JoinedAt { get; private set; }

    private Member()
    {
        Name = string.Empty;
        Email = string.Empty;
        StudentCode = string.Empty;
    }

    /// <summary>
    /// Tạo thành viên mới.
    /// </summary>
    public static Member Create(
        string name,
        string email,
        string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên không được để trống.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email không hợp lệ.");

        if (string.IsNullOrWhiteSpace(studentCode))
            throw new ArgumentException("Mã sinh viên không được để trống.");

        return new Member
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email,
            StudentCode = studentCode,
            JoinedAt = DateTime.Now
        };
    }

    /// <summary>
    /// Kiểm tra trạng thái thành viên.
    /// </summary>
    public bool IsActive()
    {
        return JoinedAt <= DateTime.Now;
    }
}