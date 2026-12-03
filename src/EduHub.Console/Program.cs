using EduHub.Domain.Entities;
using EduHub.Domain.Enums;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("====================================================");
Console.WriteLine(" EduHub - Ch01: Domain Modeling + 7-step demo");
Console.WriteLine("====================================================");

// 1. Tao CLB
var club = Club.Create(
    "CLB Cong nghe DTHU",
    "CLB sinh yeu thich lap trinh va khoi nghiep sang tao");
Console.WriteLine($"\n1. Tao CLB: {club.Name}");

// 2. Them 3 thanh vien (qua AddMember, khong sua list truc tiep)
var members = new List<Member>
{
    Member.Create("Nguyen Van A", "a@dthu.edu.vn", "DH240001"),
    Member.Create("Tran Thi B", "b@dthu.edu.vn", "DH240002"),
    Member.Create("Le Van C", "c@dthu.edu.vn", "DH240003")
};
foreach (var member in members)
    club.AddMember(member);
Console.WriteLine($"2. Them {club.MemberCount()} thanh vien: " +
                  string.Join(", ", club.Members.Select(m => m.Name)));

// 3. Tao su kien (suc chua 2 de demo ca truong hop het cho)
var evt = Event.Create(
    club.Id,
    "Workshop ASP.NET Core",
    DateTime.Today.AddDays(7),
    capacity: 2,
    isOnline: false);
Console.WriteLine($"3. Tao su kien: {evt.Title} | {evt.Date:dd/MM/yyyy} | " +
                  $"suc chua {evt.Capacity} | {evt.GetLocation()}");

// 4. Dang ky (trang thai Pending)
var registrations = new List<Registration>();
foreach (var member in members.Take(2))
{
    var registration = Registration.Create(member, evt, registrations.Count);
    registrations.Add(registration);
    Console.WriteLine($"4. {member.Name} dang ky -> {registration.Status}");
}

// 5. Xac nhan (Pending -> Confirmed)
foreach (var registration in registrations)
    registration.Confirm();
Console.WriteLine($"5. Da xac nhan {registrations.Count(r => r.Status == RegistrationStatus.Confirmed)} phieu");

// 6. Check-in: mot bang QR, mot bang thu cong
var checkIns = new List<CheckIn>
{
    CheckIn.Create(registrations[0], CheckInMethod.QR),
    CheckIn.Create(registrations[1], CheckInMethod.Manual)
};
Console.WriteLine("6. Check-in:");
foreach (var checkIn in checkIns)
    Console.WriteLine("   - " + checkIn.Summary());

// 7. Bao cao tham du
Console.WriteLine("\n7. BAO CAO THAM DU");
Console.WriteLine($"   Su kien        : {evt.Title}");
Console.WriteLine($"   Da dang ky / suc chua : {registrations.Count}/{evt.Capacity}");
Console.WriteLine($"   Da check-in    : {checkIns.Count}");
foreach (var member in members)
{
    var registration = registrations.FirstOrDefault(r => r.MemberId == member.Id);
    var status = registration?.Status.ToString() ?? "Chua dang ky";
    var attended = checkIns.Any(c => c.RegistrationId == registration?.Id);
    Console.WriteLine($"   - {member.Name,-15} {status,-10} " +
                      $"{(attended ? "Da check-in" : "Chua check-in")}");
}

// 8. Thu nghiem vi pham luat nghiep vu (moi thao tac deu bi tu choi)
Console.WriteLine("\n8. THU VI PHAM LUAT (mong doi co loi)");

registrations[1].Cancel();
try
{
    registrations[1].Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("   [+] " + ex.Message);
}

try
{
    Registration.Create(members[2], evt, registrations.Count);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("   [+] " + ex.Message);
}

var pending = Registration.Create(members[0], evt, 0);
try
{
    CheckIn.Create(pending);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("   [+] " + ex.Message);
}

try
{
    club.AddMember(members[0]);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("   [+] " + ex.Message);
}

Console.WriteLine("\nHoan tat demo Ch01.");
