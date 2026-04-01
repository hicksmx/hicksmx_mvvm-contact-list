using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using hicksmx_mvvm_contact_list.Services;
using System.Collections.ObjectModel;

namespace hicksmx_mvvm_contact_list.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    private readonly ContactsStore _store;
    private readonly INavigation _navigation;

    public ObservableCollection<hicksmx_mvvm_contact_list.Models.ContactItem> Contacts => _store.Contacts;

    public ContactsViewModel(ContactsStore store, INavigation navigation)
    {
        _store = store ?? new ContactsStore();
        _navigation = navigation;
    }

    [RelayCommand]
    async Task AddContactAsync()
    {
        await _navigation.PushAsync(new Views.MainPage());
    }

    [RelayCommand]
    async Task ShowDetailsAsync(hicksmx_mvvm_contact_list.Models.ContactItem contact)
    {
        if (contact == null) return;
        await _navigation.PushAsync(new Views.ContactDetailsPage(contact));
    }
}
