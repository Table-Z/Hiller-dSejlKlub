using HSKlib.Exceptions;
using HSKlib.Model;
using HSKlib.Repository;

PostRepository postRepository = new PostRepository();
BoatRepository boatRepository = new BoatRepository();
BookingRepository bookingRepository = new BookingRepository();
EventRepository eventRepository = new EventRepository();
MemberRepository memberRepository = new MemberRepository();

#region Populate
//Add members to repository
try
{
    memberRepository.Add(new Member("Andreas", "Hansen", 28, "Sjællandsgade 28", "20202020", "mail1@mail.dk", true));
    memberRepository.Add(new Member("Josefine", "Jensen", 24, "Lollandsgade 21", "21212121", "mail2@mail.dk", false));
    memberRepository.Add(new Member("Louise", "Hansen", 28, "Sjællandsgade 28", "22222222", "mail3@mail.dk", true));

}
catch (MemberRegistrationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}

//Add boats to repository
try
{
    boatRepository.Add(new MotorBoat("M3", "Aluminium", "Liv", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, MotorBoatType.PlanningHull, 10));
    boatRepository.Add(new SailBoat("S1", "Aluminium", "Lykke", "1998", "ABC1234", "ABABC12345A112", 100, false, 18, SailBoatType.OptimistJolle));
    boatRepository.Add(new SailBoat("S2", "Aluminium", "Andrea", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.Sniper));

}
catch (BoatRegistrationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}

Member memberBooking = memberRepository.Get(2);
Boat boatBooking = boatRepository.Get(2);

//Add booking to repository
try
{
    bookingRepository.Add(new Booking(DateOnly.FromDateTime(DateTime.Now), new TimeOnly(18, 30), new TimeOnly(10, 30), memberBooking, boatBooking));
}
catch (BookingRegistrationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}

//Add Post to repository
try
{
    postRepository.Add(new Post("Title1", "Description1", "img.png"));
    postRepository.Add(new Post("Title2", "Description2", "img.png"));
    postRepository.Add(new Post("Title3", "Description3", "img.png"));
}
catch (PostCreationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}

//Add Event to repository
try
{
    eventRepository.Add(new Event(DateTime.Now.AddDays(2), "Title1", "Description1", "image.png"));
    eventRepository.Add(new Event(DateTime.Now.AddDays(4), "Title2", "Description2", "image.png"));
    eventRepository.Add(new Event(DateTime.Now.AddDays(6), "Title3", "Description3", "image.png"));
}
catch (EventCreationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}
#endregion
#region PrintAll
Console.WriteLine("Members:");
foreach(Member member in memberRepository.GetAll())
{
    Console.WriteLine(member);
}
Console.WriteLine();

Console.WriteLine("Boats:");
foreach (Boat boat in boatRepository.GetAll())
{
        Console.WriteLine(boat);
}
Console.WriteLine();
Console.WriteLine("Bookings:");
foreach (Booking booking in bookingRepository.GetAll())
{
    Console.WriteLine(booking);
}
Console.WriteLine();
Console.WriteLine("Post:");
foreach (Post post in postRepository.GetAll())
{
    Console.WriteLine(post);
}
Console.WriteLine();
Console.WriteLine("Event:");
foreach (Event eventEntry in eventRepository.GetAll())
{
    Console.WriteLine(eventEntry);
}
Console.WriteLine();
#endregion
#region Search/Filter
Console.WriteLine("Members found:");
foreach (Member member in memberRepository.Search("Louise"))
{
    Console.WriteLine(member);
}
Console.WriteLine();

Console.WriteLine("Post found:");
foreach (Post post in postRepository.Search("description1"))
{
    Console.WriteLine(post);
}
Console.WriteLine();

Console.WriteLine("Boats found:");
foreach (Boat boat in boatRepository.Search(SailBoatType.OptimistJolle))
{
    Console.WriteLine(boat);
}
Console.WriteLine();
Console.WriteLine("Booking found:");
foreach (Booking booking in bookingRepository.Search(0))
{
    Console.WriteLine(booking);
}
Console.WriteLine();
#endregion
#region Repair
boatRepository.Get(1).AddRepairToBoat("Needs new cylinders");
boatRepository.Get(2).AddRepairToBoat("Broke the sail");
boatRepository.Get(2).ChangeRepairStatus(0);

Console.WriteLine("Repair logs for boats");
foreach (Boat boat in boatRepository.GetAll())
{
    Console.WriteLine($"Boat ID: {boat.Id}");
    boat.GetRepairLog();
    Console.WriteLine();
}
Console.WriteLine("All unavailable boats");
foreach (Boat boat in boatRepository.IsAvailable(false))
{
    Console.WriteLine(boat);
}
#endregion