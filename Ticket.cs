using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public class Ticket
    {
        public int TicketID { get; set; }
        public int BookingID { get; set; }
        public int SeatID { get; set; }
        public int ShowtimeID { get; set; }
        public decimal Price { get; set; }

        // Navigation properties for related entities
        public Booking? Booking { get; set; }
        public Seat? Seat { get; set; }
        public Showtime? Showtime { get; set; }
    }

}
