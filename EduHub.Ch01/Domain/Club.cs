
namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho câu lạc bộ sinh viên.
/// </summary>
public class Club
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public List<Member> Members { get; private set; }

    private Club()
    {
        Name = string.Empty;
        Description = string.Empty;
        Members = new List<Member>();
    }

    /// <summary>
    /// Tạo câu lạc bộ mới.
    /// </summary>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên CLB không được để trống.");

        return new Club
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description ?? string.Empty,
            CreatedAt = DateTime.Now,
            Members = new List<Member>()
        };
    }

    /// <summary>
    /// Thêm thành viên vào câu lạc bộ.
    /// </summary>
    public void AddMember(Member member)
    {
        if (member == null)
            throw new ArgumentNullException(nameof(member));

        if (Members.Any(m => m.Id == member.Id))
            throw new InvalidOperationException("Thành viên đã tồn tại.");

        Members.Add(member);
    }

    /// <summary>
    /// Đếm số lượng thành viên.
    /// </summary>
    public int MemberCount()
    {
        return Members.Count;
    }
}
