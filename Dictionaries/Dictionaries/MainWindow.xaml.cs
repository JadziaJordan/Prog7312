using System;
using System.Windows;
using System.Windows.Controls;

namespace Dictionaries
{
    public partial class MainWindow : Window
    {
        // ✅ Create your custom dictionary instance
        SmartDictionary<string, Device> deviceDictionary = new SmartDictionary<string, Device>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // ✅ ADD button logic
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string id = txtDeviceId.Text.Trim();
            string status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please enter a Device ID and select a Status.");
                return;
            }

            if (deviceDictionary.ContainsKey(id))
            {
                MessageBox.Show("Device already exists.");
                return;
            }

            Device newDevice = new Device(id, status);
            deviceDictionary.Add(id, newDevice);
            RefreshList();
        }

        // ✅ UPDATE button logic
        private void Update_Click(object sender, RoutedEventArgs e)
        {
            string id = txtDeviceId.Text.Trim();
            string status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please enter a Device ID and select a Status.");
                return;
            }

            if (!deviceDictionary.ContainsKey(id))
            {
                MessageBox.Show("Device not found.");
                return;
            }

            Device updatedDevice = new Device(id, status);
            deviceDictionary.Update(id, updatedDevice);
            RefreshList();
        }

        // ✅ REMOVE button logic
        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            string id = txtDeviceId.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please enter a Device ID.");
                return;
            }

            if (!deviceDictionary.ContainsKey(id))
            {
                MessageBox.Show("Device not found.");
                return;
            }

            deviceDictionary.Remove(id);
            RefreshList();
        }

        // ✅ Refresh ListBox after every change
        private void RefreshList()
        {
            lstDevices.Items.Clear();

            foreach (var pair in deviceDictionary.GetAll())
            {
                lstDevices.Items.Add(pair.Value.ToString());
            }
        }
    }
}
