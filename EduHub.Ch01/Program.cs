
using EduHub.Ch01.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. TẠO CÂU LẠC BỘ
Console.WriteLine("===== 1. TAO CAU LAC BO =====");

var club = Club.Create(
    "Tech Club",
    "Cau lac bo cong nghe thong tin");

Console.WriteLine($"Ten CLB: {club.Name}");
Console.WriteLine($"Mo ta: {club.Description}");

// 2. THÊM 3 THÀNH VIÊN
Console.WriteLine("\n===== 2. THEM THANH VIEN =====");

var member1 = Member.Create(
    "Nguyen Van An",
    "an@gmail.com",
    "SV001");

var member2 = Member.Create(
    "Tran Thi Binh",
    "binh@gmail.com",
    "SV002");

var member3 = Member.Create(
    "Le Van Cuong",
    "cuong@gmail.com",
    "SV003");

club.AddMember(member1);
club.AddMember(member2);
club.AddMember(member3);

Console.WriteLine($"So thanh vien: {club.MemberCount()}");

// 3. TẠO SỰ KIỆN
Console.WriteLine("\n===== 3. TAO SU KIEN =====");

var eventItem = EduHub.Ch01.Domain.Event.Create(
    club.Id,
    "Workshop AI",
    DateTime.Now.AddDays(7),
    50,
    false);

Console.WriteLine($"Ten su kien: {eventItem.Title}");
Console.WriteLine($"Suc chua: {eventItem.Capacity}");

// 4. ĐĂNG KÝ VÀ XÁC NHẬN
Console.WriteLine("\n===== 4. DANG KY SU KIEN =====");

var registration1 =
    Registration.Create(member1.Id, eventItem.Id);

var registration2 =
    Registration.Create(member2.Id, eventItem.Id);

Console.WriteLine($"An: {registration1.Status}");
Console.WriteLine($"Binh: {registration2.Status}");

registration1.Confirm();
registration2.Confirm();

Console.WriteLine("Da xac nhan 2 dang ky.");

Console.WriteLine($"An: {registration1.Status}");
Console.WriteLine($"Binh: {registration2.Status}");

// 5. CHECK-IN
Console.WriteLine("\n===== 5. CHECK-IN =====");

var checkIn = CheckIn.Create(
    registration1.Id,
    CheckInMethod.QRCode);

Console.WriteLine($"Thanh vien: {member1.Name}");
Console.WriteLine(checkIn.Summary());

// 6. BÁO CÁO
Console.WriteLine("\n===== 6. BAO CAO THAM DU =====");

var registrations = new[]
{
    registration1,
    registration2
};

var checkIns = new[]
{
    checkIn
};

Console.WriteLine($"So dang ky: {registrations.Length}");
Console.WriteLine($"So check-in: {checkIns.Length}");

Console.WriteLine("Danh sach thanh vien:");

Console.WriteLine($"- {member1.Name}");
Console.WriteLine($"- {member2.Name}");

Console.WriteLine("\n===== KET THUC CHUONG TRINH =====");
