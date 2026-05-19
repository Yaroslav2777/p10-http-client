using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using p10_http_client.ViewModels;
using System;

namespace p10_http_client.Views
{
    public class AddWorkoutPage : Page
    {
        public MainViewModel VM => App.ViewModel;

        public AddWorkoutPage()
        {
            DataContext = VM;

            var panel = new StackPanel { Spacing = 8 };
            var activityBox = new TextBox { Header = "Activity" };
            activityBox.SetBinding(TextBox.TextProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("NewActivity"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            var durBox = new NumberBox { Header = "Duration (min)" };
            durBox.SetBinding(NumberBox.ValueProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("NewDuration"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            var distBox = new NumberBox { Header = "Distance (km)" };
            distBox.SetBinding(NumberBox.ValueProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("NewDistance"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            var calBox = new NumberBox { Header = "Calories" };
            calBox.SetBinding(NumberBox.ValueProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("NewCalories"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            var datePicker = new DatePicker();
            datePicker.SetBinding(DatePicker.DateProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("NewDate"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            var notesBox = new TextBox { Header = "Notes", AcceptsReturn = true, Height = 100 };
            notesBox.SetBinding(TextBox.TextProperty, new Microsoft.UI.Xaml.Data.Binding { Path = new PropertyPath("NewNotes"), Mode = Microsoft.UI.Xaml.Data.BindingMode.TwoWay });
            var saveBtn = new Button { Content = "Save" };
            saveBtn.Click += async (s, e) => {
                await VM.AddWorkoutAsync();
                MainWindow.Instance?.RootFrameControl?.Navigate(typeof(WorkoutsPage));
            };

            panel.Children.Add(activityBox);
            panel.Children.Add(durBox);
            panel.Children.Add(distBox);
            panel.Children.Add(calBox);
            panel.Children.Add(datePicker);
            panel.Children.Add(notesBox);
            panel.Children.Add(saveBtn);

            Content = panel;
        }
    }
}
