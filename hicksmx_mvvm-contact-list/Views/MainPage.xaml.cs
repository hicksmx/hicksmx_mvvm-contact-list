using hicksmx_mvvm_contact_list.ViewModels;
using hicksmx_mvvm_contact_list.Services;

namespace hicksmx_mvvm_contact_list.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        var app = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(ContactsStore)) as ContactsStore ?? new ContactsStore();
        BindingContext = new AddContactViewModel(app, Navigation);
    }
}
