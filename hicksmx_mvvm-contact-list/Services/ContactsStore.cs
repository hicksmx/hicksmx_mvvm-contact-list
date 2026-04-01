using System.Collections.ObjectModel;

namespace hicksmx_mvvm_contact_list.Services;

public class ContactsStore
{
    public ObservableCollection<hicksmx_mvvm_contact_list.Models.ContactItem> Contacts { get; } = new();

    public ContactsStore()
    {
        // seed with sample data
        Contacts.Add(new hicksmx_mvvm_contact_list.Models.ContactItem { Name = "Alice Johnson", Email = "alice@example.com", Phone = "123-456-7890", Description = "Friend from school" });
        Contacts.Add(new hicksmx_mvvm_contact_list.Models.ContactItem { Name = "Bob Smith", Email = "bob@example.com", Phone = "987-654-3210", Description = "Work colleague" });
    }

    public void Add(hicksmx_mvvm_contact_list.Models.ContactItem contact)
    {
        Contacts.Add(contact);
    }

    public void Update(hicksmx_mvvm_contact_list.Models.ContactItem contact)
    {
        var existing = Contacts.FirstOrDefault(c => c.Id == contact.Id);
        if (existing is null) return;
        existing.Name = contact.Name;
        existing.Email = contact.Email;
        existing.Phone = contact.Phone;
        existing.Description = contact.Description;
    }
}
