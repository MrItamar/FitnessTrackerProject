using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ViewModel.Scripts;
using FitnessTrackerProject.Models;

namespace View
{
    public partial class CoachProgramsUserControl : UserControl
    {
        private readonly int _coachId;

        private CoachStudioUserControl _parentStudio;

        public CoachProgramsUserControl() { }

        public CoachProgramsUserControl(int coachId, CoachStudioUserControl parentStudio)
        {
            InitializeComponent();
            _coachId = coachId;
            _parentStudio = parentStudio;
        }

        private void EditProgram_Click(object sender, RoutedEventArgs e)
        {
            var program = lstPrograms.SelectedItem as ProgramChoiceItem;
            if (program == null) return;

            _parentStudio.OpenEditTab(program.Id);
        }

        public void Reload()
        {
            int selectedId = (lstPrograms.SelectedItem as ProgramChoiceItem)?.Id ?? -1;
            var items = new List<ProgramChoiceItem>();

            try
            {
                //Getting all the coach's programs
                items = ProgramRepository.GetProgramsForCoach(_coachId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your programs: " + ex.Message, "Coach Studio");
            }
            //updating UI
            lstPrograms.ItemsSource = items;
            panelEmpty.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            lstPrograms.SelectedItem = items.FirstOrDefault(i => i.Id == selectedId);
            ShowDetails();
        }

        private void Programs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowDetails();
        }

        private void ShowDetails()
        {
            //getting the current program chosen
            var program = lstPrograms.SelectedItem as ProgramChoiceItem;

            if (program == null)
            {
                panelDetails.Visibility = Visibility.Collapsed;
                txtNoSelection.Visibility = Visibility.Visible;
                return;
            }

            txtProgramName.Text = program.Name;
            txtProgramInfo.Text = program.Subtitle == "" ? program.Stats : program.Subtitle + " · " + program.Stats;

            var days = new List<ProgramDayItem>();
            //updating UI to show days
            try
            {
                days = TraineeRepository.GetProgramDays(program.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load this program: " + ex.Message, "Coach Studio");
            }

            lstDays.ItemsSource = days;
            panelDetails.Visibility = Visibility.Visible;
            txtNoSelection.Visibility = Visibility.Collapsed;
        }

        private void DeleteProgram_Click(object sender, RoutedEventArgs e)
        {
            //getting the current program chosen
            var program = lstPrograms.SelectedItem as ProgramChoiceItem;
            if (program == null) return;

            var answer = MessageBox.Show(
                "Delete \"" + program.Name + "\"? Its days and exercises will be deleted too.",
                "Coach Studio", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes) return;

            try
            {
                //Deleting the chosen program
                ProgramRepository.DeleteProgram(program.Id, _coachId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the program: " + ex.Message, "Coach Studio");
                return;
            }
            //reloading UI
            Reload();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            _parentStudio.OpenCreateTab();
        }
    }
}