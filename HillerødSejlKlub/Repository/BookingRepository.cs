using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Repository
{
    public class BookingRepository : IBookingRepository
    {
        List<Booking> _bookingRepo = new List<Booking>();


        //Don't know if I did it right

        public void Add(Booking booking)
        {
            _bookingRepo.Add(booking);
        }

        public void Delete(int id)
        {
            Booking booking = Get(id);
            {
                _bookingRepo.Remove(booking);
            }
        }
        public void Update(int id, Booking booking)
        {
            Booking bookingToUpdate = Get(id);
            {
                _bookingRepo.Remove(bookingToUpdate);
                _bookingRepo.Add(booking);
            }
        }
        public Booking? Get(int id)
        {
            foreach (Booking booking in _bookingRepo)
            {
                if (booking.Id == id) return booking;
            }
            return null;
        }

        public List<Booking> GetAll()
        {
            foreach (Booking booking in _bookingRepo)
            {
                Console.WriteLine(booking);
            }
            return null;
        }

        public void GetByOverDeadline()
        {
            TimeOnly currentTime = TimeOnly.FromDateTime(DateTime.Now);

            foreach (Booking booking in _bookingRepo)
            {
                if (booking.ToTime < currentTime)
                {
                    Console.WriteLine(booking);
                }
            }
        }

        
    }
}
