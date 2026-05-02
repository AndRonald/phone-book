namespace PhoneBook.Domain.Entities
{
    public class Contact
    {
        public int ContactId { get; set; }
        public string? ContactName{ get; set; }

        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
