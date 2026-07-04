using CommunityToolkit.Maui.Extensions;
using MachineLearningModelCreator.Resources.Styles;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Platform;
using System.Diagnostics;
using System.Reflection;

namespace MachineLearningModelCreator.Resources.Pages;

public partial class DataSetImport : ContentPage
{
    public static string FilePath = string.Empty;
    bool dropped = false;
    public DataSetImport()
	{
		InitializeComponent();
        this.Resources["LightPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 1.3f);
        this.Resources["PrimaryC"] = Theme.Primary;
        this.Resources["DarkPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 0.6f);
        this.Resources["LightSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 1.3f);
        this.Resources["SecondaryC"] = Theme.Secondary;
        this.Resources["DarkSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 0.3f);

        CLoadingScreen.IsVisible = false;

        DropGes.AllowDrop = true;
        ContinueBtn.IsEnabled = false;
        ContinueBtn.BackgroundColor = Colors.Gray;
    }

    private CancellationTokenSource? _cts;
    private bool isMouseOver = false;
    private async void DropGestureRecognizer_DragLeave(object sender, DragEventArgs e)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        isMouseOver = false;
        DropBox.BackgroundColor = (Color)this.Resources["SecondaryC"];
        DropBox.Scale = 1;
#if WINDOWS
        var WindowsDragEventArgs = e.PlatformArgs?.DragEventArgs;
        var DragUI = WindowsDragEventArgs?.DragUIOverride;

        DragUI?.Caption = " ";
        DragUI?.IsCaptionVisible = false;
        DragUI?.IsContentVisible = true;
        DragUI?.IsGlyphVisible = true;

        e.AcceptedOperation = DataPackageOperation.None;
#endif
        ContinueBtn.IsEnabled = false;
        ContinueBtn.BackgroundColor = Colors.Gray;
        FilePath = string.Empty;
        dropped = false;
    }

    private async void DropGestureRecognizer_DragOver(object sender, DragEventArgs e)
    {
        isMouseOver = true;
        _cts?.Cancel();
        _cts?.Dispose();
        DropBox.BackgroundColor = (Color)this.Resources["LightSecondaryC"];
        DropBox.Scale = 1.05;
#if WINDOWS
        var WindowsDragEventArgs = e.PlatformArgs?.DragEventArgs;
        var DragUI = WindowsDragEventArgs?.DragUIOverride;

        var DraggedOverItem = await WindowsDragEventArgs?.DataView.GetStorageItemsAsync();

        if (DraggedOverItem?.Count > 0)
        {
            foreach (var item in DraggedOverItem)
            {
                if (item is Windows.Storage.StorageFile file)
                {
                    string Fileextention = file.FileType.ToLower();
                    if(Fileextention == ".csv" || Fileextention == ".xlsx")
                    {
                        DragUI?.Caption = "Drop the File";
                        DragUI?.IsCaptionVisible = true;
                        DragUI?.IsGlyphVisible = true;
                        FilePath = file.Path;
                        Debug.WriteLine("File Path: " + FilePath);
                    }
                    else
                    {
                        DragUI?.Caption = "Invalid File Type";
                        DragUI?.IsCaptionVisible = true;
                        DragUI?.IsContentVisible = false;
                        DragUI?.IsGlyphVisible = false;
                        e.AcceptedOperation = DataPackageOperation.None;
                    }
                }
            }
        }
#endif
        
    }

    private async void DropGestureRecognizer_Drop(object sender, DropEventArgs e)
    {
        isMouseOver = false;
        _cts?.Cancel();
        _cts?.Dispose();
        DropBox.BackgroundColor = (Color)this.Resources["SecondaryC"];
        DropBox.Scale = 1;
        dropped = true;
        ContinueBtn.IsEnabled = true;
        ContinueBtn.BackgroundColor = (Color)this.Resources["SecondaryC"];
        if (dropped)
        {
            Debug.WriteLine("File Dropped: " + FilePath);
            DropBoxLab.Text = "File Dropped: " + FilePath;
            DropBoxLab.FontSize = 14;
            DropBoxImg.Source = "fileic.png";
            FileLocEntry.IsEnabled = false;
            FileLocEntry.BackgroundColor = Colors.Gray;
        }
    }

    private void FileLocEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(FileLocEntry.Text))
        {
            DropGes.AllowDrop = false;
            DropBox.BackgroundColor = Colors.Gray;
            ContinueBtn.IsEnabled = true;
            ContinueBtn.BackgroundColor = (Color)this.Resources["SecondaryC"];
        }
        else
        {
            DropGes.AllowDrop = true;
            DropBox.BackgroundColor = (Color)this.Resources["SecondaryC"];
            ContinueBtn.IsEnabled = false;
            ContinueBtn.BackgroundColor = Colors.Gray;
        }
    }

    private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        if (dropped)
        {
            dropped = false;
            ContinueBtn.IsEnabled = false;
            ContinueBtn.BackgroundColor = Colors.Gray;
            DropBoxImg.Source = "dragdrop.png";
            DropBoxLab.Text = "Drag and Drop your Dataset here";
            DropBoxLab.FontSize = 18;
            FilePath = string.Empty;
            FileLocEntry.IsEnabled = true;
            FileLocEntry.BackgroundColor = (Color)this.Resources["SecondaryC"];
            DropBox.BackgroundColor = (Color)this.Resources["SecondaryC"];
            DropBox.Scale = 1;
        }
    }

    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void ContinueBtn_Clicked(object sender, EventArgs e)
    {
        CLoadingScreen.IsVisible = true;
        await Task.Delay(10);
        if (!dropped)
        {
            FilePath = FileLocEntry.Text;
        }
        await Navigation.PushAsync(new CleanData());
        CLoadingScreen.IsVisible = false;
    }

    private void PointerGestureRecognizer_PointerEntered(object sender, PointerEventArgs e)
    {
        if (dropped)
        {
            DropBox.BackgroundColor = Colors.Red;
            DropBox.Scale = 1.05;
            DropBoxLab.TextColor = Colors.White;
            PointerEnteredBtn(sender, e);
        }
    }

    private void PointerGestureRecognizer_PointerExited(object sender, PointerEventArgs e)
    {
        DropBox.BackgroundColor = (Color)this.Resources["SecondaryC"];
        DropBox.Scale = 1;
        DropBoxLab.TextColor = (Color)this.Resources["DarkSecondaryC"];
        PointerExitedBtn(sender, e);
    }

    private void PointerEnteredBtn(object sender, PointerEventArgs e)
    {
#if WINDOWS
        if (sender is VisualElement visualElement && visualElement.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement platformView)
        {
            var handCursor = Microsoft.UI.Input.InputSystemCursor.Create(Microsoft.UI.Input.InputSystemCursorShape.Hand);

            typeof(Microsoft.UI.Xaml.UIElement).InvokeMember(
                "ProtectedCursor",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                platformView,
                new object[] { handCursor });
        }
#endif
    }

    private void PointerExitedBtn(object sender, PointerEventArgs e)
    {
#if WINDOWS
        if (sender is VisualElement visualElement && visualElement.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement platformView)
        {
            var arrowCursor = Microsoft.UI.Input.InputSystemCursor.Create(Microsoft.UI.Input.InputSystemCursorShape.Arrow);

            typeof(Microsoft.UI.Xaml.UIElement).InvokeMember(
                "ProtectedCursor",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                platformView,
                new object[] { arrowCursor });
        }
#endif
    }
}