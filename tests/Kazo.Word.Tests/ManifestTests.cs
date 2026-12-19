using Kazo.Os.App.Abstractions;

namespace Kazo.Word.Tests;

/// <summary>The app's manifest class, the source of the generated manifest.json (section 4 of the integration plan).</summary>
public sealed class ManifestTests
{
    private readonly WordApp _app = new();

    [Fact]
    public void The_app_is_the_Kazo_Word_window_app()
    {
        Assert.Equal("ca.kazo.word", _app.Id);
        Assert.Equal("Kazo Word", _app.Name);
        Assert.Equal("pub.kazo", _app.PublisherId);
        Assert.Equal("productivity", _app.Category);
        Assert.Equal(AppKind.Window, _app.Kind);
        Assert.Equal(typeof(WordWindow), _app.EntryPoint);
    }

    [Fact]
    public void Several_windows_can_run_at_once()
    {
        Assert.False(_app.SingleInstancePerUser);
    }

    [Fact]
    public void The_window_opens_at_1100_by_760_and_keeps_WordCraft_minimum()
    {
        WindowOptions window = Assert.IsType<WindowOptions>(_app.Window);
        Assert.Equal(1100, window.DefaultWidth);
        Assert.Equal(760, window.DefaultHeight);
        Assert.Equal(760, window.MinWidth);
        Assert.Equal(480, window.MinHeight);
    }

    [Fact]
    public void The_window_restarts_to_change_screen_because_moving_it_reloads_WordCraft()
    {
        // Kazo OS ADR 0295: another screen or the computer's desktop is another document, where the
        // iframe would reload, so Kazo OS warns, closes the app and starts it again there.
        WindowOptions window = Assert.IsType<WindowOptions>(_app.Window);
        Assert.True(window.CanChangeScreen);
        Assert.Equal(WindowScreenChange.Restart, window.ScreenChange);
    }

    [Fact]
    public void The_app_asks_for_the_dialogs_the_home_folder_its_settings_folder_and_launching_itself()
    {
        // Work item 2: Open and Save dialogs, the user's files, other windows. Work item 3: WordCraft's
        // settings in ~/.config/ca.kazo.word (the app's private folder).
        Assert.Equal(
            [
                AppCapabilities.DialogFileOpen,
                AppCapabilities.DialogFileSave,
                AppCapabilities.FileSystemUserHomeRead,
                AppCapabilities.FileSystemUserHomeWrite,
                AppCapabilities.FileSystemPrivateRead,
                AppCapabilities.FileSystemPrivateWrite,
                AppCapabilities.AppsLaunch,
            ],
            _app.Capabilities);
        Assert.NotEmpty(_app.FileHandlers);
    }

    [Fact]
    public void The_icon_is_declared_as_the_app_icon()
    {
        Assert.Equal(["icons/app.svg"], _app.Icons);
        AssetManifest icon = Assert.Single(_app.Assets, asset => asset.Role == "app-icon");
        Assert.Equal("icons/app.svg", icon.Path);
    }

    [Fact]
    public void Every_word_processing_format_has_a_declared_document_icon()
    {
        // Kazo OS ADR 0293: the File Explorer shows the handler's icon, an image the app declares.
        FileHandler[] editable = [.. _app.FileHandlers.Where(handler => handler.Actions.Contains("edit"))];
        Assert.NotEmpty(editable);
        foreach (FileHandler handler in editable)
        {
            Assert.NotNull(handler.Icon);
            AssetManifest asset = Assert.Single(_app.Assets, asset => asset.Path == handler.Icon);
            Assert.Equal(AssetKind.Image, asset.Kind);
            Assert.Equal("file-icon", asset.Role);
            Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "Kazo.Word", "wwwroot", handler.Icon)), handler.Icon);
        }

        Assert.DoesNotContain(_app.FileHandlers, handler => !handler.Actions.Contains("edit") && handler.Icon is not null);
    }
}
