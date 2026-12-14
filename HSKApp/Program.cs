using HSKlib.Interface;
using HSKlib.Model;
using HSKlib.Repository;

IPostRepository blogRepository = new PostRepository();
BoatRepository boatRepository = new BoatRepository();
IBookingRepository bookingRepository;
IEventRepository eventRepository;
IMemberRepository memberRepository = new MemberRepository();
