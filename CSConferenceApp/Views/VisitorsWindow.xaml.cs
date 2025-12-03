using CSConferenceApp.Models;
using CSConferenceApp.Repos;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CSConferenceApp.Views
{
    /// <summary>
    /// Interaction logic for VisitorsWindow.xaml
    /// </summary>
    public partial class VisitorsWindow : Window
    {
        //Data members
        //private readonly List<Visitor> _visitors = new List<Visitor>();
        private readonly ObservableCollection<Visitor> _visitors = new ObservableCollection<Visitor>();
        //Method members
        public VisitorsWindow()
        {
            InitializeComponent();
            Seed();
            lbVisitors.ItemsSource = _visitors;
        }

        private void Seed()
        {
            foreach(Visitor v in Data.GetVisitors())
                _visitors.Add(v);
        }

        private void BtnClear_Clicked(object sender, RoutedEventArgs e)
        {
            //Approach 1: manual
            //txtbName.Clear();

            //Approach 2: automated
            foreach(object UIElement in grdMainGrid.Children)
            {
                //Text Box
                if (UIElement is TextBox tempTextBox)
                    tempTextBox.Clear();
                //Radio Button
                else if (UIElement is RadioButton tempRadio)
                    tempRadio.IsChecked = false;
                //check box
                else if (UIElement is CheckBox tempCheckBox)
                    tempCheckBox.IsChecked = false;
                //date picker
                else if (UIElement is DatePicker tempDatePicker)
                    tempDatePicker.SelectedDate = null;
            }

            //To DO Check how to get all nested children
            foreach(RadioButton radioButton in stkStatus.Children.OfType<RadioButton>())
                radioButton.IsChecked = false;


        }

        private void BtnSubmit_Clicked(object sender, RoutedEventArgs e)
        {
            //1.Validate the data in the form
            if(ValidateFormInput())
            {
                //2. Create instance of Visitor & //3. Add to a list (display in list box)
                _visitors.Add(GetVisitorInstance());
                //lbVisitors.Items.Refresh();
                //4. Clear my form
                BtnClear_Clicked(sender, e);
            }

        }

        private bool ValidateFormInput()
        {
            //All input is required
            StringBuilder errorMessage = new StringBuilder();

            //Name
            if (string.IsNullOrEmpty(txtbName.Text))
                errorMessage.AppendLine("Name is a required field.");

            //Status
            if (rdbPro.IsChecked == false && rdbStudent.IsChecked == false && rdbTeacher.IsChecked == false)
                errorMessage.AppendLine("Select a status from the options");

            //IsSpeaker: cannot have a none valid state

            //Check-in Date
            if (!dpCheckInDate.SelectedDate.HasValue)
                errorMessage.AppendLine("Check-in date is not provided");
            else if (dpCheckInDate.SelectedDate < DateTime.Today)
                errorMessage.AppendLine("Check-in date cannot be in the past");

            //Check if there is any missing input
            if (string.IsNullOrEmpty(errorMessage.ToString()))
                return true;

            //Display error message and return false
            MessageBox.Show(errorMessage.ToString(), "Missing Data", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }

        private Visitor GetVisitorInstance()
        {
            return new Visitor()
            {
                Name = txtbName.Text,
                IsSpeaker = chkbSpeaker.IsChecked.Value,
                CheckInDate = dpCheckInDate.SelectedDate.Value,
                VisitorStatus = rdbTeacher.IsChecked.Value ? Status.Teacher :
                                rdbStudent.IsChecked.Value ? Status.Student :
                                                             Status.Professional
            };
        }

        private Visitor GetVisitorInstanceV2()
        {
            Visitor v = new Visitor();
            v.Name = txtbName.Text;
            v.IsSpeaker = chkbSpeaker.IsChecked.Value;  
            v.CheckInDate = dpCheckInDate.SelectedDate.Value;

            if(rdbTeacher.IsChecked.Value)
                v.VisitorStatus = Status.Teacher;
            else if(rdbStudent.IsChecked.Value)
                v.VisitorStatus = Status.Student;
            else
                v.VisitorStatus = Status.Professional;
            return v;
        }

        private string saveLocation = string.Empty;
        private void BtnSave_Clicked(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(saveLocation))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                //saveFileDialog.Filter = "CSV File | *.csv | Text File | *.txt"; // Description | *.ext
                saveFileDialog.Filter = "CSV File | *.csv"; // Description | *.ext
                if(saveFileDialog.ShowDialog() == true)
                {
                    saveLocation = saveFileDialog.FileName;
                }
            }

            //Write to the file the data
            if(!string.IsNullOrEmpty(saveLocation))
            {
                WriteVisitorDatatoFile();
            }
        }

        private void WriteVisitorDatatoFile()
        {
            try
            {
                StringBuilder allVisitors = new StringBuilder();

                foreach(Visitor v in _visitors)
                    allVisitors.AppendLine(v.CSVData);

                File.WriteAllText(saveLocation, allVisitors.ToString());
            }
            catch (Exception)
            {
                MessageBox.Show("Error is saving data");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
