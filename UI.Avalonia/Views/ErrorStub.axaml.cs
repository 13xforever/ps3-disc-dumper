using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace UI.Avalonia.Views;

public partial class ErrorStub : Window
{
    public ErrorStub()
    {
        InitializeComponent();
    }
    
    public override void Show()
    {
        base.Show();
        App.OnThemeChanged(this, EventArgs.Empty);
    }

    private void OnLoaded(object? sender, RoutedEventArgs e) => OnLoadedPlatform();

    partial void OnLoadedPlatform();

    private void Exit(object? sender, RoutedEventArgs e) => Close();
}