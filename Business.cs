using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Directory_Management
{
    public class Business
    {
        [Key]
        public int? BusinessID { get; set; }

        public string? Name { get; set; }

        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        // Foreign Key for Category (can accept null)
        public int? CategoryID { get; set; }  // Allowing null values

        public string? Website { get; set; }
        public decimal? Rating { get; set; }  // Rating can also accept null
    }
}
