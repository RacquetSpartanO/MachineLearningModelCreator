using CommunityToolkit.Maui.Extensions;
using MachineLearningModelCreator.Resources.Pages;
using MachineLearningModelCreator.Resources.Styles;
using System.Reflection;

namespace MachineLearningModelCreator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            this.Resources["LightPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 1.3f);
            this.Resources["PrimaryC"] = Theme.Primary;
            this.Resources["DarkPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 0.6f);
            this.Resources["LightSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 1.3f);
            this.Resources["SecondaryC"] = Theme.Secondary;
            this.Resources["DarkSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 0.3f);

            PrimCSelect.SelectedItem = colornamed(Theme.Primary);
            SeconCSelect.SelectedItem = colornamed(Theme.Secondary);

            SaCBtn.IsEnabled = false;
            SaCBtn.BackgroundColor = Colors.Gray;
        }
        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new DataSetImport());
        }

        private async void ToolbarItem_Clicked(object sender, EventArgs e)
        {
            SettingsPage.IsVisible = true;
            MainLayout.Opacity = 0.3;


            SettingsLayout.BackgroundColor = Theme.Primary;


            SaCBtn.IsEnabled = false;
            SaCBtn.BackgroundColor = Colors.Gray;
        }
        private async void PointerEnteredBtn(object sender, PointerEventArgs e)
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
            if (sender is Button currentButton)
            {
                currentButton.BackgroundColor = currentButton.BackgroundColor.AddLuminosity(0.1f);
                await currentButton.ScaleToAsync(1.05, 150, Easing.CubicOut);
            }
        }

        private async void PointerExitedBtn(object sender, PointerEventArgs e)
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
            if (sender is Button currentButton)
            {
                currentButton.BackgroundColor = currentButton.BackgroundColor.AddLuminosity(-0.1f);
                await currentButton.ScaleToAsync(1, 150, Easing.CubicOut);
            }
        }



        protected string colornamed(Color c)
        {
            string hex = c.ToHex();

            return hex switch
            {
                "#875151" => "Wine Red",
                "#518787" => "Sea Blue",
                "#4F1970" => "Violent Violet",
                "#E8E54A" => "Sparkling Yellow",
                "#2A7A2E" => "Earthy Green",
                _ => "Wine Red"
            };
        }
        private async void SaCBtn_Clicked(object sender, EventArgs e)
        {
            string? pc = PrimCSelect.SelectedItem.ToString();
            Color PC = pc switch
            {
                "Wine Red" => Color.FromArgb("#875151"),
                "Sea Blue" => Color.FromArgb("#518787"),
                "Violent Violet" => Color.FromArgb("#4F1970"),
                "Sparkling Yellow" => Color.FromArgb("#E8E54A"),
                "Earthy Green" => Color.FromArgb("#2A7A2E")
            };
            string? sc = SeconCSelect.SelectedItem.ToString();
            Color SC = sc switch
            {
                "Wine Red" => Color.FromArgb("#875151"),
                "Sea Blue" => Color.FromArgb("#518787"),
                "Violent Violet" => Color.FromArgb("#4F1970"),
                "Sparkling Yellow" => Color.FromArgb("#E8E54A"),
                "Earthy Green" => Color.FromArgb("#2A7A2E"),
            };
            Theme.Primary = PC;
            Theme.Secondary = SC;

            this.BackgroundColor = Theme.Primary;
            CtnBtn.BackgroundColor = Theme.Secondary;
            SettingsPage.IsVisible = false;
            MainLayout.Opacity = 1;
        }

        private void CBtn_Clicked(object sender, EventArgs e)
        {
            SettingsPage.IsVisible = false;
            MainLayout.Opacity = 1;
        }

        private void CSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool com = PrimCSelect.SelectedIndex != -1 && SeconCSelect.SelectedIndex != -1;
            bool same = PrimCSelect.SelectedItem == SeconCSelect.SelectedItem;
            if (!com || same)
            {
                SaCBtn.IsEnabled = false;
                SaCBtn.BackgroundColor = Colors.Gray;
            }
            else
            {
                SaCBtn.IsEnabled = true;
                SaCBtn.BackgroundColor = Theme.Secondary;
            }
        }
    }
}
