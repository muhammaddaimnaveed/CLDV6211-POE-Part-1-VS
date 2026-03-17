using System.ComponentModel.DataAnnotations;

namespace EventEaseMVC.Models
{
    public class Booking
    {
        [Display(Name = "Booking ID")]
        public int BookingID { get; set; }
        public int VenueID { get; set; }
        public Venue? Venue { get; set; }
        public int EventID { get; set; }
        public Event? Event { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }


        


    }
}
