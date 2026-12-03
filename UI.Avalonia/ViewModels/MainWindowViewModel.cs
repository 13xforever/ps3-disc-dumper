using System;
using System.Diagnostics;
using System.Linq;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IrdLibraryClient;
using Ps3DiscDumper;
using Ps3DiscDumper.POCOs;

namespace UI.Avalonia.ViewModels;

public sealed partial class MainWindowViewModel : ObservableObject, IDisposable
{
    private readonly SettingsViewModel settingsPage = new();
    private readonly MainViewModel mainPage;
    private Settings oldSettings;

    public MainWindowViewModel() => CurrentPage = mainPage = new(settingsPage);

    [NotifyPropertyChangedFor(nameof(InSettings))]
    [ObservableProperty]
    public partial ViewModelBase CurrentPage { get; set; }
    public bool InSettings => CurrentPage is SettingsViewModel;
    [ObservableProperty]
    public partial GitHubReleaseInfo? UpdateInfo { get; set; }
    [ObservableProperty]
    public partial bool? UpdateIsPrerelease { get; set; }
    [ObservableProperty]
    public partial string FormattedUpdateInfoHeader { get; set; } = "";
    [ObservableProperty]
    public partial string FormattedUpdateInfoBody { get; set; } = "";
    [ObservableProperty]
    public partial string FormattedUpdateInfoUrl { get; set; } = $"{SettingsViewModel.ProjectUrl}/releases/latest";
    [ObservableProperty]
    public partial string FormattedUpdateInfoVersion { get; set; } = "";

    [RelayCommand]
    private void ToggleSettingsPage()
    {
        if (CurrentPage is MainViewModel)
        {
            oldSettings = SettingsProvider.Settings;
            CurrentPage = settingsPage;
        }
        else
        {
            SettingsProvider.Save();
            CurrentPage = mainPage;
            if (!mainPage.DumperIsReady)
                return;
            
            var newSettings = SettingsProvider.Settings;
            if (newSettings.DumpNameTemplate != oldSettings.DumpNameTemplate
                || newSettings.OutputDir != oldSettings.OutputDir
                || newSettings.IrdDir != oldSettings.IrdDir
                || newSettings.CopyBdmv != oldSettings.CopyBdmv
                || newSettings.CopyPs3Update != oldSettings.CopyPs3Update)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    Log.Debug("Settings were changed, trying to re-scan the disc if present…");
                    mainPage.ResetViewModelCommand.Execute(null);
                    mainPage.ScanDiscsCommand.Execute(null);
                }, DispatcherPriority.Background);
            }
        }
    }

    internal async void CheckUpdatesAsync()
    {
        try
        {
            var (ver, rel) = await Updater.CheckUpdatesAsync().ConfigureAwait(false);
            if (ver is null || rel is null)
                return;

            Dispatcher.UIThread.Post(() =>
            {
                UpdateInfo = rel;
                UpdateIsPrerelease = rel.Prerelease;
                FormattedUpdateInfoHeader = rel.Name ?? "";
                FormattedUpdateInfoVersion = $"Download v{rel.TagName.TrimStart('v')}";
                FormattedUpdateInfoBody = rel.Body ?? "";
            });
        }
        catch (Exception e)
        {
            Log.Warn(e, "Failed to check for updates");
        }
    }
    
    public void Dispose()
    {
        mainPage.Dispose();
        OnDisposePlatform();
    }

    partial void OnDisposePlatform();
}