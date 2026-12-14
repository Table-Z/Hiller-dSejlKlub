using HSKlib.Model;

namespace HSKlib.Interface;

public interface IBookingRepository
{
    void Add(Booking entry);
    Booking? Get(int id);
    Booking? Update(int id, Booking entry);
    void Delete(int id);
}
