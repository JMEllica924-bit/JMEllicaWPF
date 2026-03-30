using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_Ellica
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string[] names = new string[100];
        string[] ages = new string[100];
        string[] addresses = new string[100];
        string[] programs = new string[100];
        string[] yr_levels = new string[100];
        string[] id = new string[100];
        char status = 'A';
        int index = 0;
        private int updatedIndex = -1;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string yearlevel = "";
            string name = txtFullname.Text;
            string age = txtage.Text;
            string address = txtAddress.Text;
            string program = comboBoxProgram.Text;
            string id = txtId.Text;
            if (rbOne.IsChecked == true) yearlevel = "1";
            else if (rbTwo.IsChecked == true) yearlevel = "2";
            else if (rbThree.IsChecked == true) yearlevel = "3";
            else if (rbFour.IsChecked == true) yearlevel = "4";

            string data = $"{name} - {age} - {address} - {program} = {yearlevel} - {id}";

            if (name == "" || age == "" || address == "" || program == "" || yearlevel == "" || id == "" )
            {
                MessageBox.Show("Please fill all fields", "Student Data", MessageBoxButton.OK);
                return;
            }

            if (!int.TryParse(txtage.Text, out int parsedage))
            {
                MessageBox.Show("Age must be a valid number!", "Error", MessageBoxButton.OK);
                return;
            }
            if (!int.TryParse(txtId.Text, out int parsedid))
            {
                MessageBox.Show("ID must be a valid number!", "Error", MessageBoxButton.OK);
                return;
            }
            SaveData(name, age, address, program, yearlevel, id);
            ClearData();

        }


        /**
* Clears the form data after the sava action
*/
        private void ClearData()
        {
            txtFullname.Clear();
            txtAddress.Clear();
            txtage.Clear();
            txtId.Clear();
            comboBoxProgram.SelectedIndex = -1;
            rbOne.IsChecked = false;
            rbTwo.IsChecked = false;
            rbThree.IsChecked = false;
            rbFour.IsChecked = false;
        }




        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = dataGrid.SelectedIndex;
            if (index >= 0)
            {
                txtFullname.Text = names[index];
                txtage.Text = ages[index];
                txtAddress.Text = addresses[index];
                comboBoxProgram.Text = programs[index];




                if (yr_levels[index] == "1") rbOne.IsChecked = true;
                else if (yr_levels[index] == "2") rbTwo.IsChecked = true;
                else if (yr_levels[index] == "3") rbThree.IsChecked = true;
                else if (yr_levels[index] == "4") rbFour.IsChecked = true;
                //make the delete data button enabled
                btnDeleteData.IsEnabled = true;
                //change the status to E or Update
                status = 'E';
                updatedIndex = index;
            }
        }
        /**
         * Perform the save action. There are two save action here.
         * Add - Add the new data to the array
         * Update - updates the data from the array
         */
        private void SaveData(string n, string ag, string a, string p, string y, string i)
        {
            if (status == 'A')
            {
                //save to array
                names[index] = n;
                ages[index] = ag;
                addresses[index] = a;
                programs[index] = p;
                yr_levels[index] = y;
                id [index] = i;

                //add to datagrid
                dataGrid.Items.Add(new
                {
                    Firstname = names[index],
                    Age = ages[index],
                    Address = addresses[index],
                    Program = programs[index],
                    YearLevel = yr_levels[index],
                    Id = id[index]
                });
                //increment index
                index++;
                //display message
                MessageBox.Show("New data successfully added!", "Student Form", MessageBoxButton.OK);
            }
            else if (status == 'E' && updatedIndex >= 0)
            {
                //update data on the given index
                names[updatedIndex] = n;
                ages[updatedIndex] = ag;
                addresses[updatedIndex] = a;
                programs[updatedIndex] = p;
                yr_levels[updatedIndex] = y;
                id[updatedIndex] = i;
                //reresh datagrid
                RefreshGrid();
                //set the status and updatedIndex to default
                status = 'A';
                updatedIndex = -1;
                //display message
                MessageBox.Show("Student data successfully updated!", "Student Form", MessageBoxButton.OK);
            }
        }

        private void btnClearAll_Click(object sender, RoutedEventArgs e)
        {
            int deleteIndex = dataGrid.SelectedIndex;

            if (deleteIndex == -1)
            {
                dataGrid.Items.Clear();
             
                ClearData();
                char status = 'A'; 

                string[] names = new string[100];
                string[] ages = new string[100];
                string[] addresses = new string[100];
                string[] programs = new string[100];
                string[] yr_levels = new string[100];
                string[] id = new string[100];
                MessageBox.Show("All data cleared.");
            }

        }
        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            int deleteIndex = dataGrid.SelectedIndex;

            if (deleteIndex == -1)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }


            ShiftElements(deleteIndex);
            //decrement the size
            index--;
            //update the grid
            RefreshGrid();
            //disables the delete button after deleting
            btnDeleteData.IsEnabled = false;
            //clears the data
            ClearData();
            MessageBox.Show("Student data deleted successfully!", "Student Form", MessageBoxButton.OK);
        }

        /**
         * This function refreshes the data grid
         */
        private void RefreshGrid()
        {
            dataGrid.Items.Clear();
            for (int i = 0; i < index; i++)
            {
                dataGrid.Items.Add(new
                {
                    Firstname = names[i],
                    age = ages[i],
                    Address = addresses[i],
                    Program = programs[i],
                    YearLevel = yr_levels[i],
                    Id = id[i],
                });
            }
        }
        private void ShiftElements(int deletedIndex)
        {
            for (int i = deletedIndex; i < index - 1; i++)
            {
                names[i] = names[i + 1];
                ages[i] = ages[i + 1];
                addresses[i] = addresses[i + 1];
                programs[i] = programs[i + 1];
                yr_levels[i] = yr_levels[i + 1];
                id[i] = id[i + 1];

            }
        }

       
    }
}