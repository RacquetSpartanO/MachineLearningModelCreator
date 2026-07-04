using CommunityToolkit.Maui.Extensions;
using MachineLearningModelCreator.Resources.Styles;
using Microsoft.Maui.Controls.Shapes;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;

namespace MachineLearningModelCreator.Resources.Pages;

public partial class CleanData : ContentPage, INotifyPropertyChanged
{
    //Timer variables
    private IDispatcherTimer executionTimer;
    private int elap_time;

    private int col = 3;
    public int Column
    {
        get => col;
        set
        {
            col = value;
            OnPropertyChanged(nameof(Column));
        }
    }

    public ObservableCollection<string> CollectionRow { get; set; } = new();
    public List<string> allitems = new();
    public List<string> backup = new();
    public List<bool> emptied = new();
    public float[] limits = new float[2];
    public string tempFilPath = DataSetImport.FilePath;

    private bool _edited = false;
    public bool edited
    {
        get => _edited;
        set
        {
            if (_edited != value)
            {
                _edited = value;
                UpdateCtnBtn();
            }

        }
    }
    private bool _saved = false;
    public bool Saved
    {
        get => _saved;
        set
        {
            if (_saved != value)
            {
                _saved = value;
                UpdateCtnBtn();
            }
        }
    }
    private async Task LoadCol(string[] csvCells)
    {
        CollectionRow.Clear();
        foreach (var cell in csvCells)
        {
            CollectionRow.Add(cell);
        }
        allitems = csvCells.ToList();
        for (int i = 0; i < allitems.Count; i++)
        {
            if (allitems[i] == "")
            {
                emptied.Add(true);
            }
            else
            {
                emptied.Add(false);
            }
        }
    }
    public void UpdateCtnBtn()
    {
        if (!edited)
        {
            ContinueBtn.IsEnabled = true;
            ContinueBtn.BackgroundColor = (Color)this.Resources["SecondaryC"];
        }
        else
        {
            if (Saved)
            {
                ContinueBtn.IsEnabled = true;
                ContinueBtn.BackgroundColor = (Color)this.Resources["SecondaryC"];
            }
            else
            {
                ContinueBtn.IsEnabled = false;
                ContinueBtn.BackgroundColor = Colors.Gray;
            }
        }
    }

    public CleanData()
    {
        InitializeComponent();
        this.Resources["LightPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 1.3f);
        this.Resources["PrimaryC"] = Theme.Primary;
        this.Resources["DarkPrimaryC"] = Theme.Primary.WithLuminosity(Theme.Primary.GetLuminosity() * 0.6f);
        this.Resources["LightSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 1.3f);
        this.Resources["SecondaryC"] = Theme.Secondary;
        this.Resources["DarkSecondaryC"] = Theme.Secondary.WithLuminosity(Theme.Secondary.GetLuminosity() * 0.3f);

        CSVName.IsVisible = false;
        CSVName.IsEnabled = false;
        SaveCSV.IsEnabled = false;
        SaveCSV.BackgroundColor = Colors.Gray;

        LoadingContinueBtn.IsVisible = false;
        LoadingScreen.IsVisible = true;
        elap_time = 0;
        reasonLabel.Text = "Setting Up Table...";
        TimerLabel.IsVisible = true;
        TimerLabel.Text = "Elapsed Time - 00:00";
        SetupTimer();
        executionTimer.Start();

        Task.Run(() =>
        {
            LoadingContinueBtn.IsVisible = true;
            LoadData();
        });

        string[] lines = File.ReadAllLines(DataSetImport.FilePath);
        lines = lines[0].Split(',');
        ColumnName.ItemsSource = lines.ToList();
        DeleteColumnName.ItemsSource = lines.ToList();

        

        DataTypecn.IsEnabled = false;
        FillType.IsEnabled = false;
        DeleteReason.IsEnabled = false;
        DeleteRow.IsEnabled = false;
        DeleteRow.BackgroundColor = Colors.Gray;
        DeleteConfirm.IsVisible = false;
        DeleteConfirm.IsEnabled = false;
        OutliersEntry.IsVisible = false;
        OutliersEntry.IsEnabled = false;

        BindingContext = this;
    }

    private async void LoadData()
    {
        string[] lines = File.ReadAllLines(DataSetImport.FilePath);
        
        if (lines != null)
        {
            Column = lines[0].Split(',').Length;
            string[] currRow = lines[0].Split(',');
            for (int j=1;  j<lines.Length; j++)
            {
                string[] cr = lines[j].Split(",");
                foreach (string s in cr)
                {
                    Array.Resize(ref currRow, currRow.Length+1);
                    currRow[currRow.Length - 1] = s;
                }
            }
            await LoadCol(currRow);
            await MainThread.InvokeOnMainThreadAsync(async () => {
                executionTimer.Stop();
                await Task.Delay(10);
                LoadingScreen.IsVisible = false;
            });
        }
    }

    private void SetupTimer()
    {
        executionTimer = Dispatcher.CreateTimer();
        executionTimer.Interval = TimeSpan.FromSeconds(1);
        executionTimer.Tick += Execution_Tick;
    }

    private void Execution_Tick(object sender, EventArgs e)
    {
        elap_time++;

        TimeSpan time = TimeSpan.FromSeconds(elap_time);
        TimerLabel.Text = $"Elapsed Time - {time.ToString(@"mm\:ss")}";
    }
    private void ColumnName_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTypecn.SelectedItem = null;
        FillType.SelectedItem = null;
        if (ColumnName.SelectedItem == null)
        {
            DataTypecn.IsEnabled = false;
            FillType.IsEnabled = false;
        }
        else
        {
            DataTypecn.IsEnabled = true;
        }
    }

    private void DataTypecn_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<String> values = new List<String>();
        FillType.SelectedItem = null;
        if ((string)DataTypecn.SelectedItem == "Integer" || (string)DataTypecn.SelectedItem == "Float")
        {
            FillType.IsEnabled = true;
            values = ["Mean", "Median", "Mode"];
            FillType.ItemsSource = values;
        }
        else if (DataTypecn.SelectedItem == null)
        {
            FillType.IsEnabled = false;
        }
        else
        {
            FillType.IsEnabled = true;
            values = ["Mode", "Random"];
            FillType.ItemsSource = values;
        }
    }

    private void FillType_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] lines = File.ReadAllLines(DataSetImport.FilePath);
        int ncol = lines[0].Split(',').Count();

        

        try
        {
            if ((string)FillType.SelectedItem == "Mean")
            {
                float mean = 0;
                int tot = 0;
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    if (float.TryParse(allitems[i],out float cellvalue)){
                        mean += float.Parse(allitems[i]);
                        tot++;
                    }
                    if ((string)DataTypecn.SelectedItem == "Integer")
                    {
                        mean = (int)Math.Ceiling(mean / tot);
                    }
                    else
                    {
                        mean /= tot;
                    }
                    Debug.WriteLine($"mean : {mean}");
                }
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    if (emptied[i])
                    {
                        allitems[i] = mean.ToString();
                        edited = true;
                        Saved = false;
                    }
                }
            }
            else if ((string)FillType.SelectedItem == "Median")
            {
                float mid = 0;
                List<float> median = new();
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    if (float.TryParse(allitems[i], out float cellvalue))
                    {
                        median.Add(cellvalue);
                    }
                }
                if ((string)DataTypecn.SelectedItem == "Integer")
                {
                    mid = (int)Math.Ceiling((median[0] + median[median.Count - 1]) / 2);
                }
                else
                {
                    mid = (median[0] + median[median.Count - 1]) / 2;
                }
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    if (emptied[i])
                    {
                        allitems[i] = mid.ToString();
                        edited = true;
                        Saved = false;
                    }
                }
            }
            else if ((string)FillType.SelectedItem == "Mode")
            {
                Dictionary<string, int> counts = new Dictionary<string, int>();
                string mode = string.Empty;
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    if (!emptied[i])
                    {
                        if (counts.ContainsKey(allitems[i])){
                            counts[allitems[i]]++;
                        }
                        else
                        {
                            counts[allitems[i]] = 1;
                        }
                    }
                }
                mode = counts.OrderByDescending(x => x.Value).First().Key;
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    if (emptied[i])
                    {
                        allitems[i] = mode.ToString();
                        edited = true;
                        Saved = false;
                    }
                }
            }
            else if ((string)FillType.SelectedItem == "Random")
            {
                Random rand = new Random();
                List<string> vals = new();
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    if (!emptied[i])
                    {
                        vals.Add(allitems[i]);
                    }
                }
                for (int i = (ColumnName.SelectedIndex + ncol); i < allitems.Count; i += ncol)
                {
                    int rval = rand.Next(0, vals.Count);
                    if (emptied[i])
                    {
                        allitems[i] = vals[rval];
                        edited = true;
                        Saved = false;
                    }
                }
            }
        }
        catch
        {

        }
    }
    private async void ReBtn_Clicked(object sender, EventArgs e)
    {
        if (edited)
        {
            SaveCSV.IsEnabled = true;
            SaveCSV.BackgroundColor = (Color)this.Resources["SecondaryC"];
            ColumnName.SelectedItem = null;
        }
        await LoadCol(allitems.ToArray());
    }
    private async void ResetBtn_Clicked(object sender, EventArgs e)
    {
        edited = false;
        Saved = false;
        SaveCSV.IsEnabled = false;
        SaveCSV.BackgroundColor = Colors.Gray;
        DataSetImport.FilePath = tempFilPath;
        LoadData();
    }


    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void ContinueBtn_Clicked(object sender, EventArgs e)
    {
        LoadingScreen.IsVisible = true;
        LoadingContinueBtn.IsVisible = false;
        reasonLabel.Text = "Navigating to Next Page...";
        TimerLabel.IsVisible = false;
        await Task.Delay(10);
        var cte = new ColumnTEno();
        cte.Initiate();
        await Navigation.PushAsync(new TrainingModelPage(cte));
        LoadingScreen.IsVisible = false;
    }

    private async void PointerGestureRecognizer_PointerEntered(object sender, PointerEventArgs e)
    {
        if (sender is ImageButton currentButton)
        {
            await currentButton.RotateToAsync(-45, 250, Easing.CubicOut);
        }
    }

    private async void PointerGestureRecognizer_PointerExited(object sender, PointerEventArgs e)
    {
        if (sender is ImageButton currentButton)
        {
            await currentButton.RotateToAsync(45, 250, Easing.CubicOut);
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

    private void SaveCSV_Clicked(object sender, EventArgs e)
    {
        CSVName.IsVisible = true;
        CSVName.IsEnabled = true;
        MainCleanPage.Opacity = 0.3;
        CsvNamer.Text = String.Empty;
    }

    private void newCSVWriter(string path)
    {
        string[] finalitems = allitems.ToArray();
        string[] onerec = new string[col];
        string rec = String.Empty;
        for (int i = 0; i < finalitems.Length; i += col)
        {
            for (int j = 0; j < col; j++)
            {
                onerec[j] = finalitems[i + j];
            }
            rec = string.Join(",", onerec);
            using (StreamWriter sw = new StreamWriter(path, true))
            {
                sw.WriteLine(rec);
            }
        }
    }
    private void Saver_Clicked(object sender, EventArgs e)
    {
        string newFilePath = $"D:\\College\\Learning\\MachineLearningModelCreator\\DataSets\\{CsvNamer.Text}.csv";
        CSVName.IsVisible = false;
        CSVName.IsEnabled = false;
        MainCleanPage.Opacity = 1;
        Saved = true;
        DataSetImport.FilePath = newFilePath;

        newCSVWriter(newFilePath);
    }

    private void CsvNamer_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (CsvNamer.Text == String.Empty)
        {
            Saver.IsEnabled = false;
            Saver.BackgroundColor = Colors.Gray;
            OverWriter.IsEnabled = true;
            OverWriter.BackgroundColor = (Color)this.Resources["SecondaryC"];
        }
        else
        {
            Saver.IsEnabled = true;
            Saver.BackgroundColor = (Color)this.Resources["SecondaryC"];
            OverWriter.IsEnabled = false;
            OverWriter.BackgroundColor = Colors.Gray;
        }
    }

    private void OverWriter_Clicked(object sender, EventArgs e)
    {
        CSVName.IsVisible = false;
        CSVName.IsEnabled = false;
        Saved = true;
        MainCleanPage.Opacity = 1;

        File.WriteAllText(DataSetImport.FilePath, string.Empty);
        newCSVWriter(DataSetImport.FilePath);
    }

    private void Backer_Clicked(object sender, EventArgs e)
    {
        CSVName.IsVisible = false;
        CSVName.IsEnabled = false;
        MainCleanPage.Opacity = 1;
    }

    private void DeleteRow_Clicked(object sender, EventArgs e)
    {
        backup = new List<string>(allitems);
        int deletion = 0;
        try
        {
            if ((string)DeleteReason.SelectedItem == "Empty")
            {
                for (int i = (DeleteColumnName.SelectedIndex + col); i < allitems.Count; i += col)
                {
                    if (allitems[i] == string.Empty)
                    {
                        allitems.RemoveRange(i - DeleteColumnName.SelectedIndex, col);
                        deletion++;
                        edited = true;
                        Saved = false;
                    }
                }
            }
            else if ((string)DeleteReason.SelectedItem == "Repeated")
            {
                Dictionary<string, int> itemCounts = new Dictionary<string, int>();
                bool[] toDelete = new bool[allitems.Count/col];

                for (int i = (DeleteColumnName.SelectedIndex + col); i < allitems.Count; i += col)
                {
                    if (itemCounts.ContainsKey(allitems[i]))
                    {
                        itemCounts[allitems[i]]++;
                        toDelete[(int)(i / col)] = true;
                    }
                    else
                    {
                        itemCounts[allitems[i]] = 1;
                    }
                }
                for (int i = (allitems.Count/col); i > 0; i--)
                {
                    int startRow = ((i * col) - col);
                    string ColumnValue = allitems[startRow + DeleteColumnName.SelectedIndex];

                    if (itemCounts[ColumnValue] > 1)
                    {
                        allitems.RemoveRange(startRow, col);
                        deletion++;
                        edited = true;
                        Saved = false;
                        itemCounts[ColumnValue]--;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message); 
        }
        DeleteConfirm.IsVisible = true;
        DeleteConfirm.IsEnabled = true;
        MainCleanPage.Opacity = 0.3;
        DeleteMessage.Text = $"Are you sure you want to delete {deletion} rows?";


        DeleteColumnName.SelectedItem = null; 
    }

    private void DeleteColumnName_SelectedIndexChanged(object sender, EventArgs e)
    {
        DeleteReason.SelectedItem = null;
        DeleteRow.IsEnabled = false;
        DeleteRow.BackgroundColor = Colors.Gray;
        if (DeleteColumnName.SelectedItem == null)
        {
            DeleteReason.IsEnabled = false;
        }
        else
        {
            DeleteReason.IsEnabled = true;
        }

    }

    private void DeleteReason_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DeleteReason.SelectedItem == null)
        {
            DeleteRow.IsEnabled = false;
            DeleteRow.BackgroundColor = Colors.Gray;
        }
        else if ((string)DeleteReason.SelectedItem == "Outliers")
        {
            DeleteRow.IsEnabled = true;
            DeleteRow.BackgroundColor = Colors.Red;

            OutliersEntry.IsVisible = true;
            OutliersEntry.IsEnabled = true;
            MainCleanPage.Opacity = 0.3;
        }
        else
        {
            DeleteRow.IsEnabled = true;
            DeleteRow.BackgroundColor = Colors.Red;
        }
    }

    private async void ConfirmBtn_Clicked(object sender, EventArgs e)
    {
        DeleteConfirm.IsVisible = false;
        DeleteConfirm.IsEnabled = false;
        MainCleanPage.Opacity = 1;

        DeleteColumnName.SelectedItem = null;

        if (edited)
        {
            SaveCSV.IsEnabled = true;
            SaveCSV.BackgroundColor = (Color)this.Resources["SecondaryC"];
        }
        await LoadCol(allitems.ToArray());
    }

    private void CANCELBtn_Clicked(object sender, EventArgs e)
    {
        DeleteConfirm.IsVisible = false;
        DeleteConfirm.IsEnabled = false;
        MainCleanPage.Opacity = 1;

        allitems = backup;
    }

    private void LowerLimit_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (LowerLimit.Text != string.Empty)
        {
            limits[0] = float.Parse(LowerLimit.Text);
            if (UpperLimit.Text != string.Empty)
            {
                OConfirmBtn.BackgroundColor = (Color)this.Resources["SecondaryC"];
                OConfirmBtn.IsEnabled = true;
            }
        }
        else
        {
            limits[0] = 0;
            if (UpperLimit.Text == string.Empty)
            {
                OConfirmBtn.BackgroundColor = Colors.Gray;
                OConfirmBtn.IsEnabled = false;
            }
        }
    }

    private void UpperLimit_TextChanged(object sender, TextChangedEventArgs e)
    {

        if (UpperLimit.Text != string.Empty)
        {
            limits[1] = float.Parse(UpperLimit.Text);
            if (LowerLimit.Text != string.Empty)
            {
                OConfirmBtn.BackgroundColor = (Color)this.Resources["SecondaryC"];
                OConfirmBtn.IsEnabled = true;
            }
        }
        else
        {
            limits[1] = 0;
            if (LowerLimit.Text == string.Empty)
            {
                OConfirmBtn.BackgroundColor = Colors.Gray;
                OConfirmBtn.IsEnabled = false;
            }
        }
    }

    private void OCANCELBtn_Clicked(object sender, EventArgs e)
    {
        OutliersEntry.IsVisible = false;
        OutliersEntry.IsEnabled = false;
        MainCleanPage.Opacity = 1;

        DeleteReason.SelectedItem = null;
    }

    private void OConfirmBtn_Clicked(object sender, EventArgs e)
    {
        backup = new List<string>(allitems);
        int deletion = 0;
        for (int i = (allitems.Count - col) + DeleteColumnName.SelectedIndex; i >= col; i -= col)
        {
            if (float.Parse(allitems[i]) < limits[0] || float.Parse(allitems[i]) > limits[1])
            {
                allitems.RemoveRange(i - DeleteColumnName.SelectedIndex, col);
                deletion++;
                edited = true;
                Saved = false;
            }
        }
        OutliersEntry.IsVisible = false;
        OutliersEntry.IsEnabled = false;
        DeleteConfirm.IsVisible = true;
        DeleteConfirm.IsEnabled = true;
        DeleteMessage.Text = $"Are you sure you want to delete {deletion} rows?";
        LowerLimit.Text = string.Empty;
        UpperLimit.Text = string.Empty;
    }
}