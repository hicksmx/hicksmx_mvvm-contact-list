using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using hicksmx_mvvm_contact_list.Services;

namespace hicksmx_mvvm_contact_list.ViewModels;

public partial class ContactDetailsViewModel : ObservableObject
{
    private readonly ContactsStore _store;
    private readonly INavigation _navigation;

    [ObservableProperty]
    hicksmx_mvvm_contact_list.Models.ContactItem contact;

    [ObservableProperty]
    bool isEditing = false;

    public ContactDetailsViewModel(ContactsStore store, INavigation navigation, hicksmx_mvvm_contact_list.Models.ContactItem contact)
    {
        _store = store ?? new ContactsStore();
        _navigation = navigation;
        Contact = contact;
    }

    [RelayCommand]
    async Task BackAsync()
    {
        await _navigation.PopAsync();
    }

    [RelayCommand]
    void Edit()
    {
        IsEditing = true;
    }

    [RelayCommand]
    void Save()
    {
        IsEditing = false;
        _store.Update(Contact);
    }
}
