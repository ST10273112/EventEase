using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required(ErrorMessage = "Please select an event.")]
        public int EventID { get; set; }

        [Required(ErrorMessage = "Please select a venue.")]
        public int VenueID { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer email is required.")]
        [EmailAddress]
        [StringLength(100)]
        public string CustomerEmail { get; set; } = string.Empty;

        // Auto‑set fields
        public DateTime BookingDate { get; set; } = DateTime.Now;
        public string? UniqueBookingRef { get; set; }

        // Status column – required by database
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Confirmed";

        // Navigation properties
        [ForeignKey("EventID")]
        public virtual Event? Event { get; set; }

        [ForeignKey("VenueID")]
        public virtual Venue? Venue { get; set; }
    }
}