using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EFCORE2
{
    public class Attendee
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(150)]
        public string FullName { get; set; }
        [Required, StringLength(200)]
        public string Email { get; set; }
        [StringLength(150)]
        public string Street { get; set; }
        [StringLength(100)]
        public string City { get; set; }
        [StringLength(100)]
        public string Country { get; set; }
        [StringLength(20), Column("ZipCode")]
        public string PostalCode { get; set; }
        [NotMapped]
        public string FullAddress => $"{Street}, {City}, {Country}, {PostalCode}";
        public Badge? Badge { get; set; }
    }
}
