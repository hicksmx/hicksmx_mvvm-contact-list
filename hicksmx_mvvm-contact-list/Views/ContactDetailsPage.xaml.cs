using hicksmx_mvvm_contact_list.Models;
using hicksmx_mvvm_contact_list.Services;
using hicksmx_mvvm_contact_list.ViewModels;

namespace hicksmx_mvvm_contact_list.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(ContactItem contact)
    {
        InitializeComponent();
        var app = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(ContactsStore)) as ContactsStore ?? new ContactsStore();
        BindingContext = new ContactDetailsViewModel(app, Navigation, contact);
    }
}
