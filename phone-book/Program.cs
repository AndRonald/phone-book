using Microsoft.EntityFrameworkCore;
using PhoneBook.Domain.Entities;
using PhoneBook.EFCore.Context;
using System.Runtime.CompilerServices;


//aqui tive dificuldade, pq tinha que criar antes o banco. 
//sem contar a referencia aos projetos. os outros dois devem ser uma class library e não um console.


namespace PhoneBook
{
    class Program
    {
        public static void Main(string[] args)
        {
            var operationSwitch = true;

            while (operationSwitch)
            {
                Console.WriteLine("1 - Created");
                Console.WriteLine("2- Update");
                Console.WriteLine("3 - Read");
                Console.WriteLine("4 - Delete");

                int choose = int.Parse(Console.ReadLine()!);

                switch (choose)
                {
                    case 1:
                        Console.Write("Contact name: ");
                        string name = Console.ReadLine()!;

                        Console.Write("Contact email: ");
                        string email = Console.ReadLine()!;

                        Console.Write("Phone number: ");
                        string phone = Console.ReadLine()!;

                        Create(name, email, phone);
                        break;
                    case 2:
                        Console.Write("phone number? ");
                        string lastPhone = Console.ReadLine()!;
                        
                        Console.Write("new phone number? ");
                        string newContactPhoneNumber = Console.ReadLine()!;
                        
                        Console.Write("new email? ");
                        string newEmail = Console.ReadLine()!;

                        Console.Write("new name? ");
                        string newName = Console.ReadLine()!;

                        Update(lastPhone, newContactPhoneNumber, newEmail, newName);
                        break;
                    case 3:
                        var contacts = ReadAll();

                        foreach (var contact in contacts)
                        {
                            Console.WriteLine($"" +
                                $"{contact.ContactId}, " +
                                $"{contact.ContactName}, " +
                                $"{contact.ContactEmail}, " +
                                $"{contact.ContactPhone}"
                            );

                        }
                        break;
                    case 4:
                        Console.Write("id? ");
                        int id = int.Parse(Console.ReadLine()!);

                        Delete(id);
                        break;
                    case 0:
                        operationSwitch = false;
                        break;
                }
            }
        }

        public static void Create(string? contactName, string? contactEmail, string? contactPhone)
        {
            using (var context = new AppDbContext())
            {
                var contact = new Contact()
                {
                    ContactEmail = contactEmail,
                    ContactName = contactName,
                    ContactPhone = contactPhone
                };

                context.Contacts.Add(contact);
                context.SaveChanges();
                Console.WriteLine("Success operation!");
            }
        }

        public static void Update(string contactNumber, string newContactPhoneNumber, string newEmail, string newContactName)
        {
            if (newContactPhoneNumber == null)
                throw new Exception("Telefone não pode ser null");

            using (var context = new AppDbContext())
            {
                var contact = context.Contacts.FirstOrDefault(c => c.ContactPhone == contactNumber);

                if (contact == null || contact.ContactId == 0)
                    throw new Exception("Não foi possível encontrar esse phone");

                contact.ContactPhone = newContactPhoneNumber;
                contact.ContactEmail = newEmail;
                contact.ContactName = newContactName;

                context.Contacts.Update(contact);
                context.SaveChanges();
            }
        }

        public static IEnumerable<Contact> ReadAll()
        {
            using (var context = new AppDbContext())
            {
                var contacts =  context.Contacts.ToList();

                return contacts;
            }
        }

        public static void Delete(int id)
        {
            using (var context = new AppDbContext())
            {
                var contact = context.Contacts.FirstOrDefault(c => c.ContactId == id);

                if (contact != null)
                {
                    context.Contacts.Remove(contact);
                    context.SaveChanges();
                }
            }
        }
    }
}
