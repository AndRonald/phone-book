namespace PhoneBook.EFCore
{
    public static class AppConfig
    {
        public static string GetConnectionString()
        {
            return "Server=(localdb)\\RonaldProjetos;Database=PhoneBook;Trusted_Connection=True;";
        }
    }
}