namespace PhoneBook.EFCore
{
    public static class AppConfig
    {
        public static string GetConnectionString()
        {
            return "Server=(localdb)\\LocalDBDemo;Database=PhoneBook;Trusted_Connection=True;";
        }
    }
}