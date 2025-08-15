using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace InternApi.Models
{
        [Table("Listsdb")]
        public class ListItem
        {
            [Key]
            public int Id { get; set; }
        }
}
