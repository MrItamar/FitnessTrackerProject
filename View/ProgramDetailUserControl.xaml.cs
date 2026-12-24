using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using ViewModel.Scripts;
using FitnessTrackerProject.Models;
namespace View
{
    public partial class ProgramDetailUserControl : UserControl
    {
        private int _userId;

        public ProgramDetailUserControl(int userId, int programId)
        {
            InitializeComponent();
            _userId = userId;
            LoadProgram(programId);
        }

        private void LoadProgram(int programId)
        {
            try
            {
                //Loading the chosen program
                ProgramChoiceItem program = TraineeRepository.GetProgramById(programId);

                if (program == null)
                {
                    txtName.Text = "This program no longer exists";
                    return;
                }
                //updating UI
                txtName.Text = program.Name;
                txtSubtitle.Text = program.Subtitle;
                txtCoach.Text = "by " + program.CoachName;
                txtInitial.Text = program.Initial;
                picBrush.ImageSource = ImageHelper.LoadPicture(program.PicturePath);

                //Getting days
                List<ProgramDayItem> days = TraineeRepository.GetProgramDays(programId);
                lstDays.ItemsSource = days;

                if (days.Count == 0) txtNoDays.Visibility = Visibility.Visible;
                else txtNoDays.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the program: " + ex.Message);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navigation = NavigationService.GetNavigationService(this);
            if (navigation != null)
            {
                if (navigation.CanGoBack)
                {
                    navigation.GoBack(); // Goes back to Explore or WorkoutHub automatically
                }
                else
                {
                    navigation.Navigate(new WorkoutHubUserControl(_userId));
                }
            }
        }
        // "Start" opens the WorkoutHub with this exercise already selected
        private void StartExercise_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string exerciseName = button.Tag as string;

            ExercisePool.Initialize();
            if (ExercisePool.GetByName(exerciseName) == null)
            {
                MessageBox.Show(exerciseName + " can't be counted from a video yet.");
                return;
            }

            NavigationService navigation = NavigationService.GetNavigationService(this);
            if (navigation != null)
            {
                navigation.Navigate(new WorkoutHubUserControl(_userId, exerciseName));
            }
        }
        private void StartDay_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ProgramDayItem day = btn.Tag as ProgramDayItem;
            if (day == null || day.Exercises == null || day.Exercises.Count == 0)
            {
                MessageBox.Show("This day has no exercises.", "Workout");
                return;
            }

            // Collect all exercise names in this day
            List<string> exerciseList = new List<string>();
            foreach (var ex in day.Exercises)
            {
                exerciseList.Add(ex.Name);
            }

            NavigationService navigation = NavigationService.GetNavigationService(this);
            if (navigation != null)
            {
                navigation.Navigate(new WorkoutHubUserControl(_userId, exerciseList));
            }
        }
    }
}