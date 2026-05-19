using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using p10_http_client.ViewModels;
using System;

namespace p10_http_client.Views
{
    public class WorkoutsPage : Page
    {
        public MainViewModel VM => App.ViewModel;

        private Button _refreshBtn;
        private Button _addBtn;
        private ListView _listView;

        public WorkoutsPage()
        {
            DataContext = VM;

            var stack = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            var filterBox = new TextBox { Width = 200, PlaceholderText = "Filter by activity" };
            filterBox.SetBinding(TextBox.TextProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("FilterActivity"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            var minCalBox = new NumberBox { Width = 120, Header = "Min Calories" };
            minCalBox.SetBinding(NumberBox.ValueProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("MinCalories"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            _refreshBtn = new Button { Content = "Refresh" };
            _addBtn = new Button { Content = "Add" };
            _refreshBtn.Click += async (s, e) => await VM.LoadWorkoutsAsync();
            _addBtn.Click += (s, e) => MainWindow.Instance?.RootFrameControl?.Navigate(typeof(AddWorkoutPage));

            stack.Children.Add(filterBox);
            stack.Children.Add(minCalBox);
            stack.Children.Add(_refreshBtn);
            stack.Children.Add(_addBtn);

            _listView = new ListView();
            _listView.SetBinding(ListView.ItemsSourceProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("Workouts") });

            var root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.Children.Add(stack);
            Grid.SetRow(_listView, 1);
            root.Children.Add(_listView);

            Content = root;

            _ = VM.LoadWorkoutsAsync();
        }
    }
}
