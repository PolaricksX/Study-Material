using CSConferenceApp.Models;
using CSConferenceApp.Repos;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using CSConferenceApp.Views;


namespace CSConferenceApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Organizer> _organizers = new List<Organizer>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAddOrganizer_Clicked(object sender, RoutedEventArgs e)
        {
            //Capture Data
            //Required data: Name and availability (error message and stop execution)
            //Name
            if (string.IsNullOrEmpty(txtbName.Text))
            {
                MessageBox.Show("Please enter a name.\nName is a required field",
                    "Missing Data", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //Available
            List<CheckBox> availableValues = stkpAvailable.Children.OfType<CheckBox>().ToList();
            string checkedAvailableValues = string.Empty;

            foreach(CheckBox checkBox in availableValues)
            {
                if(checkBox.IsChecked == true)
                {
                    checkedAvailableValues += checkBox.Content.ToString() + ".";
                }
            }

            if (string.IsNullOrEmpty(checkedAvailableValues))
            {
                MessageBox.Show("Please select an availability slot.\nAvailability is a required field",
                    "Missing Data", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //Optional data: country and city
            string country = (cmbCountries.SelectedItem as ComboBoxItem)?.Content.ToString();
            string city = cmbCities.SelectedItem?.ToString();

            //Save to the app
            //1. Create instance of Organizer
            Organizer organizer = new Organizer()
            {
                Name = txtbName.Text,
                Availability = checkedAvailableValues,
                Country = string.IsNullOrEmpty(country) ? "NA" : country,
                City = string.IsNullOrEmpty(city) ? "NA" : city
            };

            //2. Add to the list
            _organizers.Add(organizer);

            //Save to the disk
            if(SaveOrganizerData(organizer))
            {
                //Confirmation message
                MessageBox.Show($"Organizer {organizer.Name} saved successfully", "Added Organizer");
                //Clear the form
                txtbName.Clear();
                foreach (CheckBox checkBox in availableValues)
                    checkBox.IsChecked = false;
                cmbCountries.SelectedIndex = -1;
                cmbCities.SelectedIndex = -1;
            }
        }

        private bool SaveOrganizerData(Organizer organizer)
        {
            try
            {
                File.AppendAllText(App.OrganizerFile, organizer.ToString() + "\n");
                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error saving data to file.\n{e.Message}", "Save error");
                return false;
            }
        }

        private void cmbCountries_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Need to explain more once we finish saving
            string selectedCountry = ((sender as ComboBox).SelectedItem as ComboBoxItem)?.Content.ToString();

            //MessageBox.Show(selectedCountry);
            //Change the city combo box
            if(selectedCountry is not  null)
            {
                switch(selectedCountry)
                {
                    case "Canada":
                        cmbCities.ItemsSource = Data.GetCanadianCities();
                        break;
                    case "United States":
                        cmbCities.ItemsSource = Data.GetAmericanCities();
                        break;
                    case "Other":
                        cmbCities.ItemsSource = Data.GetWorldCities();
                        break;
                }
            }

        }

        private void btnOpenOrganizerFile_Clicked(object sender, RoutedEventArgs e)
        {
            using(Process process = new Process())
            {
                process.StartInfo.FileName = Path.GetFullPath(App.OrganizerFile);
                process.StartInfo.UseShellExecute = true; 
                process.Start();
            }
        }

        private void expAllOrganizers_Expanded(object sender, RoutedEventArgs e)
        {
            try
            {
                expAllOrganizers.Content = File.ReadAllText(App.OrganizerFile);
            }
            catch (Exception)
            {

            }
        }

        private void btnGotoVisitors_Click(object sender, RoutedEventArgs e)
        {
            VisitorsWindow visitorsWindow = new VisitorsWindow();

            visitorsWindow.Show();
            //visitorsWindow.ShowDialog();

            this.Close();
        }
    }
}


//for reference
//string name = txtbName.Text;
//MessageBox.Show(name);

//MessageBox.Show(
//    $"Welcome {txtbName.Text} to WPF Intro",
//    "Welcome message",
//    MessageBoxButton.OKCancel,
//    MessageBoxImage.Information);