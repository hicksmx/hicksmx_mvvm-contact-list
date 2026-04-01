using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using hicksmx_mvvm_contact_list.Services;
using System.Collections.ObjectModel;

namespace hicksmx_mvvm_contact_list.ViewModels;

public partial class AddContactViewModel : ObservableObject
{
    private readonly ContactsStore _store;
    private readonly INavigation _navigation;

    [ObservableProperty]
    string name = string.Empty;

    [ObservableProperty]
    string email = string.Empty;

    [ObservableProperty]
    string phone = string.Empty;

    [ObservableProperty]
    string description = string.Empty;

    public ObservableCollection<hicksmx_mvvm_contact_list.Models.ContactItem> Contacts => _store.Contacts;

    public AddContactViewModel(ContactsStore store, INavigation navigation)
    {
        _store = store ?? new ContactsStore();
        _navigation = navigation;
    }

    [RelayCommand]
    async Task SaveAsync()
    {
        var contact = new hicksmx_mvvm_contact_list.Models.ContactItem
        {
            Name = Name,
            Email = Email,
            Phone = Phone,
            Description = Description
        };

        _store.Add(contact);

        // clear fields
        Name = Email = Phone = Description = string.Empty;

        // navigate to contacts page
        await _navigation.PushAsync(new Views.ContactsPage());
    }
}
