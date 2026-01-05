using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementKeuangan
{
    public partial class Form1 : Form
    {
        private MySqlConnection koneksi;
        private MySqlDataAdapter adapter;
        private MySqlCommand perintah;
        private DataSet ds = new DataSet();
        private DataTable dt;
        private string alamat, query;
        public Form1()
        {
            alamat = "server=localhost; database=finance_app; username=root; password=;";
            koneksi = new MySqlConnection(alamat);
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi.Open();
                string sql = "SELECT * FROM users WHERE username=@u AND password_hash=@p";
                perintah = new MySqlCommand(sql, koneksi);
                perintah.Parameters.AddWithValue("@u", txtUsername.Text);
                string passwordHash = ComputeSha256Hash(txtPassword.Text);
                perintah.Parameters.AddWithValue("@p", passwordHash);

                MySqlDataReader dr = perintah.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Login berhasil!");

                    // Simpan user id untuk halaman lain
                    int userId = dr.GetInt32("user_id");

                    // Buat instance Dashboard
                    Dashboard dashboard = new Dashboard(userId);

                    // Tampilkan form
                    dashboard.Show();

                    // Sembunyikan form login
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Username atau password salah!");
                }

                koneksi.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Buat instance Dashboard
            Register register = new Register();

            // Tampilkan form
            register.Show();

            // Sembunyikan form login
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

    }
}
