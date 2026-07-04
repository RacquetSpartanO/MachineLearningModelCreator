using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MachineLearningModelCreator.Resources.Pages
{
    public partial class ColumnTEno : ObservableObject
    {
        public ObservableCollection<string> ColumnNames { get; set; } = new();
        public ObservableCollection<string> backupColName { get; set; } = new();
        public int ColumnNumber { get; set; }
        public ObservableCollection<string> Fields { get; set; } = ["Standard Scaler","Min Max Scaler","Robust Scaler","One Hot Encoder",
                                "Ordinal Encoder","Polynomial Features","Quantile Transformer"];
        public ObservableCollection<bool> Enabled { get; set; } = new();
        
        public void Initiate()
        {
            string[] lines = File.ReadAllLines(DataSetImport.FilePath);
            ColumnNumber = lines[0].Split(",").Count();
            ColumnNames.Clear();
            Enabled.Clear();
            foreach (string line in lines[0].Split(","))
            {
                ColumnNames.Add(line);
                Enabled.Add(false);
                backupColName.Add(line);
            }
        }
        public void Update(string c)
        {
            ColumnNames.Clear();
            foreach (string element in backupColName)
            {
                ColumnNames.Add(element);
            }
            ColumnNames.Remove(c);
        }
    }
}
