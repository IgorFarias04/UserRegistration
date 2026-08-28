using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace UserRegistration.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<string> GenderOptions { get; } = new()
    {
        "Male",
        "Female",
        "Other"
    };
    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private DateTimeOffset? birthDate;

    [ObservableProperty]
    private string? gender;

    [ObservableProperty]
    private string cpf = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string phone = "";
    
    [RelayCommand]
    private void Save()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Date of Birth: {BirthDate?.ToString("dd/MM/yyyy")}");
        Console.WriteLine($"Gender: {Gender}");
        Console.WriteLine($"CPF: {Cpf}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Phone: {Phone}");
    }
    
    [RelayCommand]
    private void Clear()
    {
        Name = "";
        BirthDate = null;
        Gender = null;
        Cpf = "";
        Email = "";
        Phone = "";
    }
}

