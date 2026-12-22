using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;
using FitnessTrackerProject.Models;
using ViewModel.Scripts;
namespace View
{
    public partial class WorkoutHubUserControl : UserControl
    {
        private int currentUserId;

        private string _selectedExercise;
        private string _cardAExercise;
        private string _cardBExercise;
        private List<string> _dayExercises = new List<string>();
        private int _currentDayIndex = 0;
        private int? _myCoachId = null;

        public ExerciseModel SelectedExerciseType
        {
            get
            {
                return ExercisePool.GetByName(_selectedExercise);
            }
        }
        public WorkoutHubUserControl(int userId, List<string> dayExercises) : this(userId)
        {
            if (dayExercises != null && dayExercises.Count > 0)
            {
                _dayExercises = dayExercises;
                _currentDayIndex = 0;

                btnNextExercise.Visibility = Visibility.Visible;
                SelectExercise(_dayExercises[0]);
                txtHint.Text = $"Day Routine (1 of {_dayExercises.Count}): {_dayExercises[0]}";
            }
        }

        public WorkoutHubUserControl(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            ExercisePool.Initialize();
            LoadCatalogFromPool();
            LoadMyPrograms();
            LoadWorkoutStats();
        }
        private void LoadWorkoutStats()
        {
            if (currentUserId <= 0) return;

            try
            {
                // 1. Populate the "Latest result" card
                WorkoutHistoryItem latest = WorkoutRepository.GetLatestWorkout(currentUserId);
                if (latest != null)
                {
                    txtBigNumber.Text = latest.ResultValue.ToString();
                    txtUnit.Text = latest.ExerciseName.Equals("Plank", StringComparison.OrdinalIgnoreCase)
                                   ? "seconds"
                                   : $"{latest.ExerciseName.ToLower()} reps";
                    txtQuality.Text = $"{latest.TrackingQuality}%";

                    txtNote.Text = latest.ResultNote;
                    noteBadge.Background = Hex(latest.NoteIsGood ? "#DCFCE7" : "#FEF3C7");
                    txtNote.Foreground = Hex(latest.NoteIsGood ? "#15803D" : "#B45309");
                    noteBadge.Visibility = Visibility.Visible;
                }

                // 2. Populate the "Recent workouts" card
                List<WorkoutHistoryItem> recent = WorkoutRepository.GetRecentWorkouts(currentUserId);
                if (recent.Count > 0)
                {
                    txtNoHistory.Visibility = Visibility.Collapsed;
                    lstRecentWorkouts.ItemsSource = recent;
                }
                else
                {
                    txtNoHistory.Visibility = Visibility.Visible;
                    lstRecentWorkouts.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not load workouts: " + ex.Message);
            }
        }
        // Opens the hub with an exercise already selected
        public WorkoutHubUserControl(int userId, string startExercise) : this(userId)
        {
            if (!string.IsNullOrEmpty(startExercise))
            {
                SelectExercise(startExercise);
            }
        }
        private void NextExercise_Click(object sender, RoutedEventArgs e)
        {
            _currentDayIndex++;

            if (_currentDayIndex < _dayExercises.Count)
            {
                string nextExercise = _dayExercises[_currentDayIndex];
                SelectExercise(nextExercise);
                txtHint.Text = $"Day Routine ({_currentDayIndex + 1} of {_dayExercises.Count}): {nextExercise}";

                if (_currentDayIndex == _dayExercises.Count - 1)
                {
                    btnNextExercise.Content = "Finish Routine";
                }
            }
            else
            {
                MessageBox.Show("Routine complete! Great workout today.", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                btnNextExercise.Visibility = Visibility.Collapsed;
                _dayExercises.Clear();
            }
        }
        // ================================================================
        // My programs
        // ================================================================

        private void LoadMyPrograms()
        {
            try
            {
                // Coaches don't follow programs, so the card stays hidden for them
                if (!TraineeRepository.IsTrainee(currentUserId)) return;

                cardPrograms.Visibility = Visibility.Visible;
                InboxButton.Visibility = Visibility.Visible;

                int? trainerId = TraineeRepository.GetTrainerId(currentUserId);

                // Row 1: all programs of the dedicated trainer (only if the trainee has one)
                if (trainerId.HasValue)
                {
                    // Pass currentUserId here so the custom programs are loaded!
                    List<ProgramChoiceItem> fromTrainer = TraineeRepository.GetProgramsByCoach(trainerId.Value, currentUserId);

                    lstTrainerPrograms.ItemsSource = fromTrainer;
                    panelTrainerPrograms.Visibility = Visibility.Visible;

                    if (fromTrainer.Count == 0) txtNoTrainerPrograms.Visibility = Visibility.Visible;
                    else txtNoTrainerPrograms.Visibility = Visibility.Collapsed;
                }
                else
                {
                    panelTrainerPrograms.Visibility = Visibility.Collapsed;
                }

                // Row 2: programs the trainee added (skipping the trainer's ones, they are in row 1)
                List<ProgramChoiceItem> chosen = TraineeRepository.GetChosenPrograms(currentUserId);
                List<ProgramChoiceItem> others = new List<ProgramChoiceItem>();

                foreach (ProgramChoiceItem program in chosen)
                {
                    if (!trainerId.HasValue || program.CoachId != trainerId.Value)
                    {
                        others.Add(program);
                    }
                }

                lstOtherPrograms.ItemsSource = others;

                if (others.Count == 0) txtNoOtherPrograms.Visibility = Visibility.Visible;
                else txtNoOtherPrograms.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your programs: " + ex.Message);
            }
        }

        // Tapping a program opens its page inside the same frame
        private void ProgramTile_Click(object sender, MouseButtonEventArgs e)
        {
            Border tile = (Border)sender;
            int programId = Convert.ToInt32(tile.Tag);

            NavigationService navigation = NavigationService.GetNavigationService(this);
            if (navigation != null)
            {
                navigation.Navigate(new ProgramDetailUserControl(currentUserId, programId));
            }
        }

        private void BrowsePrograms_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navigation = NavigationService.GetNavigationService(this);
            if (navigation != null)
            {
                navigation.Navigate(new ExploreUserControl(currentUserId));
            }
        }
        // ================================================================
        // Load exercises from the pool
        // ================================================================

        private void LoadCatalogFromPool()
        {
            List<ExerciseModel> exercises = ExercisePool.GetAll();
            if (exercises == null || exercises.Count == 0) return;

            // Assign default cards from the pool if available
            _cardAExercise = exercises[0].Name;
            _cardBExercise = exercises.Count > 1 ? exercises[1].Name : exercises[0].Name;
            _selectedExercise = _cardAExercise;

            FillCard(cardA, iconA, nameA, subA, _cardAExercise);
            FillCard(cardB, iconB, nameB, subB, _cardBExercise);

            ExerciseModel currentModel = ExercisePool.GetByName(_selectedExercise);
            if (currentModel != null)
            {
                txtHint.Text = currentModel.IsHorizontal ? "Side view, whole body in frame" : "Side view, full body visible";
            }
        }

        // ================================================================
        // Selecting exercises
        // ================================================================

        private void ExerciseCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is Border card)) return;

            // Check if tag is ExerciseID (int) or exercise name (string)
            if (card.Tag is int exerciseId)
            {
                ExerciseModel model = ExercisePool.GetAll().FirstOrDefault(x => x.Id == exerciseId);
                if (model != null)
                {
                    SelectExercise(model.Name);
                }
            }
            else if (card.Tag is string exerciseName)
            {
                SelectExercise(exerciseName);
            }
        }

        private void SelectExercise(string exercise)
        {
            ExerciseModel model = ExercisePool.GetByName(exercise);
            if (model == null) return;

            // An exercise selected from All Exercises replaces the card that is not currently selected.
            if (!string.Equals(exercise, _cardAExercise, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(exercise, _cardBExercise, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(_selectedExercise, _cardAExercise, StringComparison.OrdinalIgnoreCase))
                {
                    _cardBExercise = exercise;
                }
                else
                {
                    _cardAExercise = exercise;
                }
            }

            _selectedExercise = exercise;

            FillCard(cardA, iconA, nameA, subA, _cardAExercise);
            FillCard(cardB, iconB, nameB, subB, _cardBExercise);

            txtHint.Text = model.Hint;
        }

        private void FillCard(Border card, TextBlock icon, TextBlock name, TextBlock subtitle, string exercise)
        {
            ExerciseModel model = ExercisePool.GetByName(exercise);
            if (model == null)
            {
                card.Visibility = Visibility.Collapsed;
                card.Tag = null;
                return;
            }

            card.Visibility = Visibility.Visible;
            card.Tag = model.Id; // Tagged with the database ExerciseID

            name.Text = model.Name;
            subtitle.Text = $"Target: {model.TargetMuscle}";

            // Assign icon glyph based on exercise name or type
            icon.Text = model.Name.IndexOf("plank", StringComparison.OrdinalIgnoreCase) >= 0 ? "\uE121" : "\uE716";

            bool selected = string.Equals(exercise, _selectedExercise, StringComparison.OrdinalIgnoreCase);

            card.BorderBrush = Hex(selected ? "#3B82F" +
                "6" : "#E5E7EB");
            card.Background = Hex(selected ? "#EFF6FF" : "#FFFFFF");
        }

        private static Brush Hex(string color)
        {
            return (Brush)new BrushConverter().ConvertFromString(color);
        }

        // ================================================================
        // All exercises window
        // ================================================================

        private void AllExercises_Click(object sender, RoutedEventArgs e)
        {
            var window = new AllExercisesWindow
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true && window.SelectedExercise != null)
            {
                string name = window.SelectedExercise.Name;
                ExerciseModel model = ExercisePool.GetByName(name);

                if (model != null)
                {
                    SelectExercise(name);
                }
                else
                {
                    MessageBox.Show(name + " can't be counted from a video yet.", "Unsupported Exercise", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        // ================================================================
        // Video upload & Live camera execution
        // ================================================================

        private void SelectVideoButton_Click(object sender, RoutedEventArgs e)
        {
            ExerciseModel model = SelectedExerciseType;
            if (model == null)
            {
                MessageBox.Show("There are no exercises available.", "Workout Tracker", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new OpenFileDialog
            {
                Filter = "Video Files|*.mp4;*.avi;*.mkv;*.mov|All Files|*.*"
            };

            if (dialog.ShowDialog() != true) return;

            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.ProcessVideo(dialog.FileName, model);
            }
        }

        private void LiveCameraButton_Click(object sender, RoutedEventArgs e)
        {
            ExerciseModel model = SelectedExerciseType;
            if (model == null)
            {
                MessageBox.Show("There are no exercises available.", "Workout Tracker", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.ProcessVideo(null, model);
            }
        }

        private void OpenInbox_Click(object sender, RoutedEventArgs e)
        {
            // 1. Ask the database who this trainee's dedicated coach is
            int? myCoachId = TraineeRepository.GetTrainerId(currentUserId);

            if (myCoachId == null)
            {
                MessageBox.Show("You don't have a coach assigned yet. Go to Explore to choose one!", "Inbox");
                return;
            }

            // 2. Launch the shared Chat Window!
            // (We pass currentUserId as the sender, and myCoachId as the receiver)
            ChatWindow chatWin = new ChatWindow(currentUserId, myCoachId.Value, "Coach");
            chatWin.Show();
        }

        private void GetAIDebrief_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. You already have the logged-in trainee's ID (assuming it's stored in a variable like currentUserId)
                int traineeId = currentUserId;

                // Fetch their name and goal to give the AI context
                var trainee = CoachRepository.GetTraineeById(traineeId);

                if (trainee == null)
                {
                    MessageBox.Show("Could not load your profile details.", "Error");
                    return;
                }

                // 2. Generate their workout history string
                string filledData = AIAnalysisWindow.BuildEfficientAIPrompt(
                    trainee.TraineeId,
                    trainee.Name,
                    trainee.Goal,
                    trainee.Details
                );

                if (string.IsNullOrWhiteSpace(filledData))
                {
                    MessageBox.Show("You haven't logged any workouts yet. Go crush a workout first!", "No Data");
                    return;
                }

                // 3. Launch the window in "Trainee" mode!
                AIAnalysisWindow aiWindow = new AIAnalysisWindow(false,filledData);
                aiWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to launch AI Debrief: " + ex.Message, "Error");
            }
        }
    }
}