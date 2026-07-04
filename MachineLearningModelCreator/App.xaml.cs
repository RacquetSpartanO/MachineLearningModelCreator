using Microsoft.Extensions.DependencyInjection;
using MachineLearningModelCreator.Resources.Pages;

namespace MachineLearningModelCreator
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage());
        }
    }
}