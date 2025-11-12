using ApplicationWpf;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows;

namespace ApplicationWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtUser.Text) || string.IsNullOrWhiteSpace(TxtPass.Text))
            {
                MessageBox.Show("Felhasználónév és jelszó kötelező!");
                return;
            }

            MySqlConnection conn = Connect.GetConnection();

            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO datas (Version, UserName, Password, RegTime, ModTime) " +
                "VALUES (@version, @username, @passwor, @regtime, @modtime)", conn);

            cmd.Parameters.AddWithValue("@version", TxtVersion.Text);
            cmd.Parameters.AddWithValue("@username", TxtUser.Text);
            cmd.Parameters.AddWithValue("@password", TxtPass.Text);
            cmd.Parameters.AddWithValue("@regtime", DateTime.Now);
            cmd.Parameters.AddWithValue("@modtime", DateTime.Now);

            cmd.ExecuteNonQuery();

            LoadData();

            TxtVersion.Clear();
            TxtUser.Clear();
            TxtPass.Clear();

        }

        private void LoadData()
        {
            MySqlConnection conn = Connect.GetConnection();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM datas WHERE UserName = @username", conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            DataGridRecords.ItemsSource = dt.DefaultView;
        }
    }
}

