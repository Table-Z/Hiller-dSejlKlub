using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Repository;

public class BookingRepository : IBookingRepository
{
    List<Booking> _bookingRepo = new List<Booking>();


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

        //Gets a booking by Id
        public Booking Get(int id)
        {
            foreach (var booking in _bookingRepo)
            {
                if (booking.Id == id) return booking;
            }
            return null;
        }


        //Gets all bookings
        public List<Booking>? GetAll()
        {
            List<Booking>? allBookings = null;
            if (_bookingRepo != null)
            {
                allBookings = _bookingRepo;
            }
            return allBookings;
        }


    //Sees if booking is not back at booked returntime
    public List<Booking> GetByOverDeadline()
        {
            TimeOnly currentTime = TimeOnly.FromDateTime(DateTime.Now);
        List<Booking> tempList = new List<Booking>();

        foreach (Booking booking in _bookingRepo)
        {
            if (booking.ToTime < currentTime)
            {
                tempList.Add(booking);
            }
        }
        return tempList;
    }

    //Searches booking by Id
    //public List<Booking> SearchById(int id)
    //{
    //    List<Booking> _bookingRepo = new List<Booking>();
    //    foreach (Booking booking in _bookingRepo)
    //    {
    //        if (booking.Id <= id) _bookingRepo.Add(booking);
    //    }
    //    return _bookingRepo;
    //}
    public List<Booking>? Search(int id)
    {
        List<Booking>? tempList = _bookingRepo.ToList();
        List<Booking>? results = new List<Booking>();

        foreach (Booking booking in tempList)
        {
            if (booking.Id == id)
            {
                results.Add(booking);
            }
        }
        return results;
    }


    //Filters everyone out with given Id
    public List<Booking> Filter(DateOnly date)
    {
        List<Booking>? tempList = _bookingRepo.ToList();
        List<Booking>? results = new List<Booking>();

        foreach (Booking booking in tempList)
        {
            if (booking.Date != date)
            {
                results.Add(booking);
            }
        }
        return results;
    }


}
