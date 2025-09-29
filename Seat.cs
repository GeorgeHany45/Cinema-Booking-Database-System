using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public class Seat
    {
        public int SeatID { get; set; }
        public int HallID { get; set; }
        public string? Category { get; set; }

        // Navigation property for the related Hall
        public Hall? Hall { get; set; }
    }

}
