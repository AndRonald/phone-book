using Microsoft.EntityFrameworkCore;
using PhoneBook.Domain.Entities;
using PhoneBook.EFCore.Context;


//aqui tive dificuldade, pq tinha que criar antes o banco. 
//sem contar a referencia aos projetos. os outros dois devem ser uma class library e não um console.
using (var context = new AppDbContext())
{
    context.Database.EnsureDeleted();
    context.Database.EnsureCreated();
}


using (var db = new AppDbContext())
{
    var contact = new Contact
    {
        ContactEmail = "ronald@teste.com",
        ContactName = "1",
        ContactPhone = "1"
    };

    db.Contacts.Add(contact);
    db.SaveChanges();

    Console.WriteLine("REALIZADA");
}
