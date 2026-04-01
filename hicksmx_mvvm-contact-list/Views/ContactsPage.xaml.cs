using hicksmx_mvvm_contact_list.Services;
using hicksmx_mvvm_contact_list.ViewModels;

namespace hicksmx_mvvm_contact_list.Views;

public partial class ContactsPage : ContentPage
{
    private readonly ContactsStore _store;
    private ContactsViewModel _vm;

    public ContactsPage()
    {
        InitializeComponent();
        var app = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(ContactsStore)) as ContactsStore ?? new ContactsStore();
        _store = app;
        _vm = new ContactsViewModel(_store, Navigation);
        BindingContext = _vm;
        ContactsView.ItemsSource = _store.Contacts;
    }

    private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var contact = e.CurrentSelection.FirstOrDefault() as hicksmx_mvvm_contact_list.Models.ContactItem;
        if (contact == null) return;
        _vm.ShowDetailsCommand.Execute(contact);
    }

    private void OnAddContactClicked(object sender, EventArgs e)
    {
        _vm.AddContactCommand.Execute(null);
    }
}
