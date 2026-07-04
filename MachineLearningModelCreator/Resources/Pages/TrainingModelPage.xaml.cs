using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MachineLearningModelCreator.Resources.Styles;
using Python.Runtime;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;

namespace MachineLearningModelCreator.Resources.Pages;

public partial class TrainingModelPage : ContentPage
{
    public List<string> SS = [];
    public List<string> MMS = [];
    public List<string> RS = [];
    public List<string> OHE = [];
    public List<string> OE = [];
    public List<string> PF = [];
    public List<string> QT = [];
    public List<string> Dependencies = [];
    
    public string Target = string.Empty;
    private bool _ready = false;

    private double currentScale = 1.0;
    private const double MinScale = 1.0;
    private const double MaxScale = 6.0;

    public bool Ready
    {
        get => _ready;
        set
        {
            _ready = value;
            OnUpdatedRea();
        }
    }

    private readonly ColumnTEno _cte;
    public TrainingModelPage(ColumnTEno CTE)
    {
        InitializeComponent();
        this.Resources["LightPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 1.3f);
        this.Resources["PrimaryC"] = Theme.Primary;
        this.Resources["DarkPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 0.6f);
        this.Resources["LightSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 1.3f);
        this.Resources["SecondaryC"] = Theme.Secondary;
        this.Resources["DarkSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 0.3f);

        GridSearchCV_Page.IsVisible = false;
        BuildBtn.IsEnabled = false;
        BuildBtn.BackgroundColor = Colors.Gray;
        GridSearchCV_btn.IsEnabled = false;
        GridSearchCV_btn.BackgroundColor = Colors.Gray;

        TLoadingScreen.IsVisible = false;
        _cte = CTE;
        BindingContext = _cte;
    }
    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void ContinueBtn_Clicked(object sender, EventArgs e)
    {
    }
    private void UpdatedSelection()
    {

    }
    private void OnUpdatedRea()
    {
        if (!Ready)
        {
            BuildBtn.IsEnabled = false;
            BuildBtn.BackgroundColor = Colors.Gray;
            GridSearchCV_btn.IsEnabled = false;
            GridSearchCV_btn.BackgroundColor = Colors.Gray;

        }
        else
        {
            BuildBtn.IsEnabled = true;
            BuildBtn.BackgroundColor = this.Resources["SecondaryC"] as Color;
            GridSearchCV_btn.IsEnabled = true;
            GridSearchCV_btn.BackgroundColor = this.Resources["SecondaryC"] as Color;
        }
    }
    private void prune_elements(string ele)
    {
        SS.Remove(ele);
        MMS.Remove(ele);
        RS.Remove(ele);
        OHE.Remove(ele);
        OE.Remove(ele);
        PF.Remove(ele);
        QT.Remove(ele);
    }
    private void CheckBoxed_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox)
        {
            string? colnam = checkBox.BindingContext as string;
            int index = _cte.ColumnNames.IndexOf(colnam);
            if (index >= 0 && index < _cte.ColumnNames.Count)
            {
                _cte.Enabled[index] = e.Value;
            }
            Color currEn = Colors.Gray;
            if (e.Value)
            {
                currEn = (Color)this.Resources["DarkSecondaryC"];
                Dependencies.Add(colnam);
                Ready = true;
            }

            if (index < TypePickersContainer.Children.Count)
            {
                var picked = TypePickersContainer.Children[index] as Picker;
                picked?.IsEnabled = e.Value;
                picked?.BackgroundColor = currEn;
                if (!e.Value)
                {
                    picked?.SelectedItem = null;
                    var epicked = EncodePickersContainer.Children[index] as Picker;
                    epicked?.SelectedItem = null;
                    epicked?.IsEnabled = e.Value; 
                    epicked?.BackgroundColor = currEn;
                    prune_elements(colnam);
                    Dependencies.Remove(colnam);
                    if (Dependencies.Count == 0)
                    { 
                        Ready = false;
                    }
                }
            }
        }
    }

    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (sender is Picker typepicked)
        {
            string colnam = typepicked.BindingContext as string;
            int index = _cte.ColumnNames.IndexOf(colnam);
            prune_elements(colnam);
            if (index >= 0 && index < TypePickersContainer.Children.Count)
            {
                var tpicked = TypePickersContainer.Children[index] as Picker;
                var epicked = EncodePickersContainer.Children[index] as Picker;
                if (tpicked?.SelectedIndex != null)
                {
                    epicked?.IsEnabled = true;
                    epicked?.BackgroundColor = (Color)this.Resources["DarkSecondaryC"];
                    if (tpicked?.SelectedItem == "Text")
                    {
                        epicked?.ItemsSource = new List<string> { "One Hot Encoding", "Ordinal Encoding"};

                    }
                    else if (tpicked?.SelectedItem == "Integer" || tpicked?.SelectedItem == "Float")
                    {
                        epicked?.ItemsSource = new List<string> { "Standard Scalar", "Min Max Scalar", "Robust Scalar", "Quantile Transformer" };
                    }
                    else if (tpicked?.SelectedItem == "Date" || tpicked?.SelectedItem == "Boolean")
                    {
                        epicked?.ItemsSource = new List<string> { "One Hot Encoding" };
                    }
                }
                else
                {
                    epicked?.IsEnabled = false;
                    epicked?.BackgroundColor = Colors.Gray;
                    epicked?.SelectedItem = null;
                }
            }
        }
    }

    private void EnocodePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (sender is Picker enPick)
        {
            string? colnam = enPick.BindingContext as string;
            int index = _cte.ColumnNames.IndexOf(colnam);
            prune_elements(colnam);
            if (index >= 0 && index < EncodePickersContainer.Children.Count)
            {
                var epicked = EncodePickersContainer.Children[index] as Picker;
                if (epicked?.SelectedItem == "One Hot Encoding")
                {
                    OHE.Add(colnam);
                }
                else if (epicked?.SelectedItem == "Ordinal Encoding")
                {
                    OE.Add(colnam);
                }
                else if (epicked?.SelectedItem == "Standard Scalar")
                {
                    SS.Add(colnam);
                }
                else if (epicked?.SelectedItem == "Min Max Scalar")
                {
                    MMS.Add(colnam);
                }
                else if (epicked?.SelectedItem == "Robust Scalar")
                {
                    RS.Add(colnam);
                }
                else if (epicked?.SelectedItem == "Feature Transformation")
                {
                    PF.Add(colnam);
                }
                else if (epicked?.SelectedItem == "Quantile Transformer")
                {
                    QT.Add(colnam);
                }
            }
        }
    }

    private void ModelTypePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ModelTypePicker.SelectedItem != null)
        {
            if (_cte.Fields.Count == 8)
                _cte.Fields.RemoveAt(7);
            ColumnSelector.IsEnabled = true;
            ColumnSelector.Opacity = 1;
            _cte.Fields.Add(ModelTypePicker.SelectedItem as string);
            ParamEditors.IsEnabled = true; ParamEditors.Opacity = 1;
        }
        else
        {
            ColumnSelector.IsEnabled = false;
            ColumnSelector.Opacity = 0.5;
            ParamEditors.IsEnabled = false; ParamEditors.Opacity = 0.5;
        }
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

    private void BuildBtn_Clicked(object sender, EventArgs e)
    {
        string BaseDir = @"..\";

        var psi = new ProcessStartInfo();
        psi.FileName = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\PythonDependencies\Python313\python.exe";

        string deps = string.Join(",", Dependencies);
        string ssVal = string.Join(",", SS);
        string mmsVal = string.Join(",", MMS);
        string rsVal = string.Join(",", RS);
        string oheVal = string.Join(",", OHE);
        string oeVal = string.Join(",", OE);
        string pfVal = string.Join(",", PF);
        string qtVal = string.Join(",", QT);


        var Script = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\PythonDependencies\test.py";
        var lis = string.Join(",", Dependencies);

        psi.Arguments = $"\"{Script}\" \"{DataSetImport.FilePath}\" \"{ModelTypePicker.SelectedItem}\" \"{TargetPicker.SelectedItem}\" " +
                    $"\"{(string.IsNullOrEmpty(deps) ? "EMPTY" : deps)}\" " +
                    $"\"{(string.IsNullOrEmpty(ssVal) ? "EMPTY" : ssVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(mmsVal) ? "EMPTY" : mmsVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(rsVal) ? "EMPTY" : rsVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(oheVal) ? "EMPTY" : oheVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(oeVal) ? "EMPTY" : oeVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(pfVal) ? "EMPTY" : pfVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(qtVal) ? "EMPTY" : qtVal)}\"" +
                    $"\"{"BUILD"}\"";
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        psi.RedirectStandardOutput = true;
        psi.RedirectStandardError = true;
        var results = "";
        using(var process = Process.Start(psi))
        {
            //results = process.StandardOutput.ReadToEnd();
            if (process == null) throw new Exception("Failed to start Python process.");
            results = process.StandardOutput.ReadToEnd();
            string errors = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (!string.IsNullOrEmpty(errors))
                Console.WriteLine("Python error: " + errors);
        }

    }
    private async void GridSearchCV_btn_Clicked(object sender, EventArgs e)
    {
        TLoadingScreen.IsVisible = true;
        LoadLab.Text = "Preparing Pairplot...";
        GridSearchCV_Page.IsVisible = true;
        await Task.Delay(20);
            
        string BaseDir = @"..\";

        var psi = new ProcessStartInfo();
        psi.FileName = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\PythonDependencies\Python313\python.exe";

        string deps = string.Join(",", Dependencies);
        string ssVal = string.Join(",", SS);
        string mmsVal = string.Join(",", MMS);
        string rsVal = string.Join(",", RS);
        string oheVal = string.Join(",", OHE);
        string oeVal = string.Join(",", OE);
        string pfVal = string.Join(",", PF);
        string qtVal = string.Join(",", QT);


        var Script = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\PythonDependencies\test.py";
        var lis = string.Join(",", Dependencies);

        string im_loc = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\Pairplots\" + $"{GenerateRandomString()}" + ".png";

        psi.Arguments = $"\"{Script}\" \"{DataSetImport.FilePath}\" \"{ModelTypePicker.SelectedItem}\" \"{TargetPicker.SelectedItem}\" " +
                    $"\"{(string.IsNullOrEmpty(deps) ? "EMPTY" : deps)}\" " +
                    $"\"{(string.IsNullOrEmpty(ssVal) ? "EMPTY" : ssVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(mmsVal) ? "EMPTY" : mmsVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(rsVal) ? "EMPTY" : rsVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(oheVal) ? "EMPTY" : oheVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(oeVal) ? "EMPTY" : oeVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(pfVal) ? "EMPTY" : pfVal)}\" " +
                    $"\"{(string.IsNullOrEmpty(qtVal) ? "EMPTY" : qtVal)}\" " +
                    $"\"{"PAIRPLOT"}\" " +
                    $"\"{im_loc}\"";
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        psi.RedirectStandardOutput = true;
        psi.RedirectStandardError = true;
        var results = "";
        using (var process = Process.Start(psi))
        {
            //results = process.StandardOutput.ReadToEnd();
            if (process == null) throw new Exception("Failed to start Python process.");
            results = process.StandardOutput.ReadToEnd();
            string errors = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (!string.IsNullOrEmpty(errors))
                Console.WriteLine("Python error: " + errors);
        }
        PairplotHolder.Source = im_loc;
        TLoadingScreen.IsVisible = false;
    }
    public static string GenerateRandomString()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        // Pick random items from the character pool array and convert to a string
        return new string(Random.Shared.GetItems(chars.ToCharArray(), 15));
    }
    private void TargetPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (TargetPicker.SelectedItem != null)
        {
            Target = TargetPicker.SelectedItem as string;
            Dependencies.Remove(Target);
            _cte.Update(Target);
        }
    }

    private void exitGSCV_btn_Clicked(object sender, EventArgs e)
    {
        GridSearchCV_Page.IsVisible = false;
    }

    private void PinchGestureRecognizer_PinchUpdated(object sender, PinchGestureUpdatedEventArgs e)
    {
        if (sender is Image img)
        {
            if (e.Status == GestureStatus.Started)
            {
                currentScale = img.Scale;
            }
            else if (e.Status == GestureStatus.Running)
            {
                double targetScale = currentScale * e.Scale;
                targetScale = Math.Max(MinScale, Math.Min(targetScale, MaxScale));
                img.Scale = targetScale;
            }
        }
    }

    private async void ctnGSCV_btn_Clicked(object sender, EventArgs e)
    {
        TLoadingScreen.IsVisible = true;
        LoadLab.Text = "Opening Grid Serach CV";
        GridSearchCV_Page.IsVisible = true;
        await Task.Delay(20);

        string BaseDir = @"..\";

        var psi = new ProcessStartInfo();
        psi.FileName = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\PythonDependencies\Python313\python.exe";

        string deps = string.Join(",", Dependencies);
        string ssVal = string.Join(",", SS);
        string mmsVal = string.Join(",", MMS);
        string rsVal = string.Join(",", RS);
        string oheVal = string.Join(",", OHE);
        string oeVal = string.Join(",", OE);
        string pfVal = string.Join(",", PF);
        string qtVal = string.Join(",", QT);


        var Script = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\PythonDependencies\test.py";
        var lis = string.Join(",", Dependencies);

        string im_loc = @"D:\College\Learning\MachineLearningModelCreator\MachineLearningModelCreator\Resources\Pairplots\" + $"{GenerateRandomString()}" + ".png";

        psi.Arguments = $"\"{Script}\" \"{DataSetImport.FilePath}\" \"{ModelTypePicker.SelectedItem}\" \"{TargetPicker.SelectedItem}\" " +
                    $"\"{(string.IsNullOrEmpty(deps) ? "EMPTY" : deps)}\" " +   //4
                    $"\"{(string.IsNullOrEmpty(ssVal) ? "EMPTY" : ssVal)}\" " +   //5
                    $"\"{(string.IsNullOrEmpty(mmsVal) ? "EMPTY" : mmsVal)}\" " +   //6
                    $"\"{(string.IsNullOrEmpty(rsVal) ? "EMPTY" : rsVal)}\" " +   //7
                    $"\"{(string.IsNullOrEmpty(oheVal) ? "EMPTY" : oheVal)}\" " +   //8
                    $"\"{(string.IsNullOrEmpty(oeVal) ? "EMPTY" : oeVal)}\" " +   //9
                    $"\"{(string.IsNullOrEmpty(pfVal) ? "EMPTY" : pfVal)}\" " +   //10
                    $"\"{(string.IsNullOrEmpty(qtVal) ? "EMPTY" : qtVal)}\" " +   //11
                    $"\"{"GRIDSEARCH"}\"";   //12
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        psi.RedirectStandardOutput = true;
        psi.RedirectStandardError = true;
        var results = "";
        using (var process = Process.Start(psi))
        {
            //results = process.StandardOutput.ReadToEnd();
            if (process == null) throw new Exception("Failed to start Python process.");
            results = process.StandardOutput.ReadToEnd();
            string errors = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (!string.IsNullOrEmpty(errors))
                Console.WriteLine("Python error: " + errors);
        }
        PairplotHolder.Source = im_loc;
        TLoadingScreen.IsVisible = false;
    }
}
