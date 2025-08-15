namespace InternApp.Models
{
    public class List
    {
        public int ListId { get; set; }
        public String? FirstName { get; set; } = String.Empty;
        public String? LastName { get; set; } = String.Empty;
        public String? Email { get; set; } = String.Empty;
        public decimal Phone { get; set; }
        public String? University { get; set; } = String.Empty;
        public String? Department { get; set; } = String.Empty;
        public DateTime InternshipStart { get; set; }
          public DateTime InternshipEnd { get; set; }


    }
}