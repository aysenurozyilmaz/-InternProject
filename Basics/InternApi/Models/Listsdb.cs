using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternApi.Models
{
    [Table("Listsdb")]
    public partial class Listsdb
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Phone { get; set; } = null!;

        [Required, MaxLength(20)]
        public string University { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Department { get; set; } = null!;

        [Required]
        public DateTime InternshipStart { get; set; }

        [Required]
        public DateTime InternshipEnd { get; set; }
    }
}
