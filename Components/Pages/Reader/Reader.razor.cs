using BookHeaven.Core.Abstractions;
using BookHeaven.Core.Abstractions.Services;
using BookHeaven.Core.Enums;
using BookHeaven.Core.Features.Reader.Abstractions;
using BookHeaven.Reader.Components.Pages.Reader.Partials.TextSelection;
using BookHeaven.Reader.Features.Lifecycle.Services;
using BookHeaven.Reader.Features.Preferences.Services;
using BookHeaven.Reader.Features.Reader.Services;
using Microsoft.AspNetCore.Components;

namespace BookHeaven.Reader.Components.Pages.Reader;

public sealed partial class Reader : IAsyncDisposable
{
    [Parameter] public Guid Id { get; set; }

    [Inject] private PreferencesService PreferencesService { get; set; } = null!;
    [Inject] private LifeCycleService LifeCycleService { get; set; } = null!;
    [Inject] private IReaderService ReaderService { get; set; } = null!;
    [Inject] private OverlayService OverlayService { get; set; } = null!;
    [Inject] private IReaderSettingsService ReaderSettingsService { get; set; } = null!;
    [Inject] private IUrlBuilder UrlBuilder { get; set; } = null!;
    [Inject] private IAlertService AlertService { get; set; } = null!;

    private TextSelectionHandler? _textSelection;

    protected override void OnInitialized()
    {
        ReaderService.OnPageChanged += RefreshUi;
        ReaderService.OnChapterChanged += OnChapterChanged;
        ReaderService.OnTotalPagesChanged += RefreshUi;
        ReaderSettingsService.OnSettingChanged += OnSettingChanged;
        LifeCycleService.Paused += OnPaused;
        LifeCycleService.Stopped += OnPaused;
        LifeCycleService.Resumed += OnResumed;
        LifeCycleService.Destroyed += OnDestroy;
        
        PreferencesService.CurrentScreenSaverCoverPath = UrlBuilder.CoverUrl(Id);
    }

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
#if ANDROID
            SetFullscreen(true);
#endif
        }
    }

    ValueTask IAsyncDisposable.DisposeAsync()
    {
        PreferencesService.CurrentScreenSaverCoverPath = null;

        ReaderService.OnPageChanged -= RefreshUi;
        ReaderService.OnChapterChanged -= OnChapterChanged;
        ReaderService.OnTotalPagesChanged -= RefreshUi;
        ReaderSettingsService.OnSettingChanged -= OnSettingChanged;
        LifeCycleService.Paused -= OnPaused;
        LifeCycleService.Stopped -= OnPaused;
        LifeCycleService.Resumed -= OnResumed;
        LifeCycleService.Destroyed -= OnDestroy;

#if ANDROID
        SetFullscreen(false);
#endif
        return ValueTask.CompletedTask;
    }


    private void OnSettingChanged(string? settingName)
    {
        if(!string.IsNullOrEmpty(settingName) && settingName != nameof(ReaderSettingsService.ReaderSettings.SelectedFont)) return;
        ReaderService.RequestPageRecount();
        RefreshUi();
    }

    private void OnChapterChanged()
    {
        RefreshUi();
    }

    private Task RestoreHighlightsAsync() =>
        _textSelection?.RestoreHighlightsAsync() ?? Task.CompletedTask;

    private async Task NavigateToAnnotationAsync(BookAnnotation annotation)
    {
        if(_textSelection is null) return;
        OverlayService.ToggleOverlay();
        await _textSelection.NavigateToAnnotationAsync(annotation);
    }

    private Task ShowAnnotationLocationNotFoundAsync() =>
        AlertService.ShowToastAsync(Translations.ANNOTATION_LOCATION_NOT_FOUND, AlertSeverity.Warning);

    private void OnPaused()
    {
        ReaderService.PauseTimer();
    }

    private void OnResumed()
    {
        ReaderService.ResumeTimer();
    }

    private async void OnDestroy()
    {
        try
        {
            await ReaderService.SaveProgressAsync();
        }
        catch
        {
            // Ignore errors during save on destroy
        }
    }

    private void RefreshUi() => InvokeAsync(StateHasChanged);

#if ANDROID
    private static void SetFullscreen(bool enabled)
    {
        var window = Platform.CurrentActivity?.Window;
        if (window is null) return;
        if (enabled) window.AddFlags(Android.Views.WindowManagerFlags.Fullscreen);
        else window.ClearFlags(Android.Views.WindowManagerFlags.Fullscreen);
    }
#endif
}
