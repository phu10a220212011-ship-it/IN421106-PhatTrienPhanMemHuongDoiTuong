using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;
using EduHub.Ch02.Strategies;

IAppLogger logger = new ConsoleLogger();
INotificationServiceFactory factory = new NotificationServiceFactory();
INotificationService emailNotifierService = factory.Create(NotificationChannel.Email);

IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
IMemberRepository memberRepo = new InMemoryMemberRepository();
IEventRepository eventRepo = new InMemoryEventRepository();

IClubService clubService = new ClubService(clubRepo, memberRepo, emailNotifierService, logger);
IEventService eventService = new EventService(eventRepo, clubRepo, logger);
IReportService reportService = new ReportService(clubRepo, eventRepo);

eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(emailNotifierService, memberRepo));

Console.WriteLine("== 1. Tạo CLB & thành viên ==");
var club = clubService.CreateClub("Tech Club", "Câu lạc bộ công nghệ", "lead@student.dthu.edu.vn");
var m1 = clubService.AddMember(club.Id, "An", "a@student.dthu.edu.vn");
var m2 = clubService.AddMember(club.Id, "Bình", "b@student.dthu.edu.vn");

Console.WriteLine("== 2. Observer: tạo sự kiện ==");
var ev = eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));
eventService.Register(ev.Id, m1.Id);
eventService.Register(ev.Id, m2.Id);
eventService.CheckIn(ev.Id, m1.Id);

Console.WriteLine("== 3. Strategy: báo cáo CSV ==");
Console.WriteLine(reportService.Generate(new CsvReportStrategy()));

Console.WriteLine("== 4. Factory: thử các kênh thông báo ==");
foreach (var channel in Enum.GetValues<NotificationChannel>())
{
    factory.Create(channel).Send("a@student.dthu.edu.vn", $"Thử kênh {channel}");
}

Console.WriteLine("== 5. Kiểm tra dữ liệu sai ==");
try
{
    Club.Create("   ", "Lỗi tên rỗng");
}
catch (ArgumentException ex)
{
    logger.Warn(ex.Message);
}