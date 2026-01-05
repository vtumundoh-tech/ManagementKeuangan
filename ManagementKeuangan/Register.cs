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
    public partial class Register : Form
    {
        private MySqlConnection koneksi;
        public Register()
        {
            InitializeComponent();
            string alamat = "server=localhost; database=finance_app; username=root; password=;";
            koneksi = new MySqlConnection(alamat);
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan Password wajib diisi!");
                return;
            }

            try
            {
                koneksi.Open();

                // Cek apakah username sudah ada
                string cekSql = "SELECT COUNT(*) FROM users WHERE username=@u";
                MySqlCommand cekCmd = new MySqlCommand(cekSql, koneksi);
                cekCmd.Parameters.AddWithValue("@u", username);

                long count = (long)cekCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Username sudah digunakan, pilih username lain.");
                    return;
                }

                // Hash password
                string passwordHash = ComputeSha256Hash(password);

                // Insert user baru
                string sql = "INSERT INTO users (username, password_hash) VALUES (@u, @p)";
                MySqlCommand cmd = new MySqlCommand(sql, koneksi);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", passwordHash);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Registrasi berhasil!");
                this.Close(); // Tutup form registrasi
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                koneksi.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Buat instance Dashboard
            Form1 form1 = new Form1();

            // Tampilkan form
            form1.Show();

            // Sembunyikan form login
            this.Hide();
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
