using BookHeaven.Core.Abstractions;
using BookHeaven.Core.Enums;
using CommunityToolkit.Maui.Alerts;

namespace BookHeaven.Reader.Features.Alerts.Services;

public sealed class AlertService : IAlertService
{
    public async Task ShowAlertAsync(string title, string message, string? cancel = null)
    {
        await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
            title,
            message,
            cancel ?? Core.Localization.Translations.OK);
    }

    public async Task<bool> ShowConfirmationAsync(string title, string message, string? accept = null, string? cancel = null)
    {
        return await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
            title,
            message,
            accept ?? Core.Localization.Translations.YES,
            cancel ?? Core.Localization.Translations.NO);
    }

    public async Task<string> ShowPromptAsync(string title, string message, string? accept = null, string? cancel = null)
    {
        return await Application.Current!.Windows[0].Page!.DisplayPromptAsync(
            title,
            message,
            accept ?? Core.Localization.Translations.YES,
            cancel ?? Core.Localization.Translations.NO,
            maxLength: 100);
    }
    public async Task ShowToastAsync(string message, AlertSeverity alertSeverity = AlertSeverity.Info)
    {
        await Toast.Make(message).Show();
    }
}