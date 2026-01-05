using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementKeuangan
{
    public partial class Dashboard : Form
    {
        private int userId;
        public Dashboard(int id)
        {
            InitializeComponent();
            userId = id;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadSummary();
            LoadChart();
        }

        private void LoadSummary()
        {
            try
            {
                using (MySqlConnection koneksi = new MySqlConnection("server=localhost; database=finance_app; username=root; password=;"))
                {
                    koneksi.Open();

                    // TOTAL PEMASUKAN
                    string sqlIn = @"SELECT IFNULL(SUM(t.amount),0) 
                             FROM transactions t
                             JOIN categories c ON t.category_id = c.category_id
                             WHERE t.user_id=@u AND c.type='pemasukan'";

                    MySqlCommand cmdIn = new MySqlCommand(sqlIn, koneksi);
                    cmdIn.Parameters.AddWithValue("@u", userId);
                    decimal totalIn = Convert.ToDecimal(cmdIn.ExecuteScalar());

                    // TOTAL PENGELUARAN
                    string sqlOut = @"SELECT IFNULL(SUM(t.amount),0) 
                              FROM transactions t
                              JOIN categories c ON t.category_id = c.category_id
                              WHERE t.user_id=@u AND c.type='pengeluaran'";

                    MySqlCommand cmdOut = new MySqlCommand(sqlOut, koneksi);
                    cmdOut.Parameters.AddWithValue("@u", userId);
                    decimal totalOut = Convert.ToDecimal(cmdOut.ExecuteScalar());

                    // SALDO
                    decimal saldo = totalIn - totalOut;

                    // TAMPILKAN ke Label
                    lblPemasukan.Text = totalIn.ToString("N0");
                    lblPengeluaran.Text = totalOut.ToString("N0");
                    lblSaldo.Text = saldo.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Load Summary: " + ex.Message);
            }
        }

        private void LoadChart()
        {
            try
            {
                chart1.Series["Series1"].Points.Clear();

                using (MySqlConnection koneksi = new MySqlConnection("server=localhost; database=finance_app; username=root; password=;"))
                {
                    koneksi.Open();

                    string sql =
                    @"SELECT c.category_name, SUM(t.amount) AS total
              FROM transactions t
              JOIN categories c ON t.category_id = c.category_id
              WHERE t.user_id=@u
              GROUP BY c.category_name";

                    MySqlCommand cmd = new MySqlCommand(sql, koneksi);
                    cmd.Parameters.AddWithValue("@u", userId);

                    MySqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        chart1.Series["Series1"].Points.AddXY(
                            dr["category_name"].ToString(),
                            Convert.ToDecimal(dr["total"])
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Load Chart: " + ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Transaksi tr = new Transaksi(this.userId);
            tr.Show();


            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
