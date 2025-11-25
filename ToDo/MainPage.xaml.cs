using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ToDo
{
    public partial class MainPage : ContentPage
    {
        public class TaskItem

        {

            public bool IsCompleted { get; set; }

            

            public void Toggle()
            {
                IsCompleted = !IsCompleted;
            }
            

        }


        public MainPage()
        {
            InitializeComponent();
            BindingContext = new TaskViewModel();
        }

        public class TaskViewModel : INotifyPropertyChanged

        {

            private TaskItem _task;
            private List<TaskItem> Tasks ;

            public int TaskCount { get; set; }

            public TaskViewModel()

            {

                _task = new TaskItem();



                ToggleCompletedCommand = new Command(OnToggle);

                AddTaskCommand = new Command(OnAddTask);

            }



            public string IsCompletedText => $"Czy zadanie wykonane: {_task.IsCompleted}";
            public string TaskCountText => $"Liczba zadań: {TaskCount}";


            public ICommand ToggleCompletedCommand { get; }

            public ICommand AddTaskCommand { get; }



            private void OnToggle()

            {

                _task.Toggle();

                OnPropertyChanged(nameof(IsCompletedText));

            }

            private void OnAddTask()
            {
                TaskCount++;
                
                OnPropertyChanged(nameof(TaskCountText));
            }


            public event PropertyChangedEventHandler PropertyChanged;



            protected void OnPropertyChanged([CallerMemberName] string name = "")

            {

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

            }

        }

    }

}
