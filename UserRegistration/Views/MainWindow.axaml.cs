using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace UserRegistration.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var selectedGender = GenderComboBox.SelectedItem as ComboBoxItem;
        
        Console.WriteLine($"Name: {NameTextBox.Text}");
        Console.WriteLine($"Date of Birth: {BirthDatePicker.SelectedDate?.ToString("dd/MM/yyyy")}");
        Console.WriteLine($"Gender: {selectedGender?.Content}");
        Console.WriteLine($"CPF: {CpfTextBox.Text}");
        Console.WriteLine($"Email: {EmailTextBox.Text}");
        Console.WriteLine($"Phone: {PhoneTextBox.Text}");
        Console.WriteLine("\n");
    }
        
    private void ClearButton_Click(object? sender, RoutedEventArgs e)
    {
        NameTextBox.Text = string.Empty;
        BirthDatePicker.SelectedDate = null;
        GenderComboBox.SelectedIndex = -1;
        CpfTextBox.Text = string.Empty;
        EmailTextBox.Text = string.Empty;
        PhoneTextBox.Text = string.Empty;
    }
}