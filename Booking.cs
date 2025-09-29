namespace WinFormsApp1
{
    public class Booking
    {
        public int BookingID { get; set; }
        public string PaymentMethod { get; set; }
        public int CustomerID { get; set; }
        public int ShowtimeID { get; set; }

        public int? SeatID {  get; set; }
    }
}
