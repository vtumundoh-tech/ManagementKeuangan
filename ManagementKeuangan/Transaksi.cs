using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace ManagementKeuangan
{
    public partial class Transaksi : Form
    {
        private MySqlConnection koneksi;
        private MySqlDataAdapter adapter;
        private MySqlCommand perintah;
        private DataSet ds = new DataSet();
        private DataTable dt;
        private string alamat, query;
        private int userId;
        public Transaksi(int userId)
        {
            alamat = "server=localhost; database=finance_app; username=root; password=;";
            koneksi = new MySqlConnection(alamat);
            InitializeComponent();
            this.userId = userId;
            userLoginId = userId;
        }
        public static int userLoginId;


        private void LoadData()
        {
            try
            {
                koneksi.Open();

                string sql =
                @"SELECT t.transaction_id AS ID,
                 t.date AS Tanggal,
                 t.amount AS Jumlah,
                 t.note AS Catatan,
                 c.category_name AS Kategori,
                 c.type AS Jenis
          FROM transactions t
          JOIN categories c ON t.category_id = c.category_id
          WHERE t.user_id = @user
          ORDER BY t.transaction_id DESC";

                adapter = new MySqlDataAdapter(sql, koneksi);
                adapter.SelectCommand.Parameters.AddWithValue("@user", userLoginId);

                dt = new DataTable();
                adapter.Fill(dt);

                dgvTransaksi.DataSource = dt;

                koneksi.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Data Error: " + ex.Message);
            }
        }

        private void LoadKategori()
        {
            try
            {
                koneksi.Open();

                string sql =
                @"SELECT category_id, category_name
          FROM categories
          ORDER BY category_name";

                adapter = new MySqlDataAdapter(sql, koneksi);
                DataTable kategori = new DataTable();
                adapter.Fill(kategori);

                cmbKategori.DataSource = kategori;
                cmbKategori.DisplayMember = "category_name";
                cmbKategori.ValueMember = "category_id";

                koneksi.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Load Kategori: " + ex.Message);
            }
        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!rbPemasukan.Checked && !rbPengeluaran.Checked)
            {
                MessageBox.Show("Pilih jenis transaksi terlebih dahulu!");
                return;
            }

            try
            {
                koneksi.Open();

                string sql =
                @"INSERT INTO transactions (user_id, category_id, date, amount, note)
          VALUES (@u, @c, @d, @a, @n)";

                perintah = new MySqlCommand(sql, koneksi);

                perintah.Parameters.AddWithValue("@u", this.userId);
                perintah.Parameters.AddWithValue("@c", cmbKategori.SelectedValue);
                perintah.Parameters.AddWithValue("@d", dtTanggal.Value.Date);
                perintah.Parameters.AddWithValue("@a", Convert.ToDecimal(txtJumlah.Text));
                perintah.Parameters.AddWithValue("@n", txtCatatan.Text);

                perintah.ExecuteNonQuery();

                koneksi.Close();

                MessageBox.Show("Transaksi berhasil disimpan!");
                ResetForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Simpan: " + ex.Message);
            }
        }
        private void ResetForm()
        {
            rbPemasukan.Checked = false;
            rbPengeluaran.Checked = false;

            cmbKategori.SelectedIndex = 0;
            txtJumlah.Clear();
            txtCatatan.Clear();
            dtTanggal.Value = DateTime.Now;
        }


        private void button8_Click(object sender, EventArgs e)
        {
            rbPemasukan.Checked = false;
            rbPengeluaran.Checked = false;

            cmbKategori.SelectedIndex = 0;
            txtJumlah.Clear();
            txtCatatan.Clear();
            dtTanggal.Value = DateTime.Now;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi.Open();

                string keyword = txtCari.Text;

                string sql =
                @"SELECT t.transaction_id AS ID,
                 t.date AS Tanggal,
                 t.amount AS Jumlah,
                 t.note AS Catatan,
                 c.category_name AS Kategori,
                 c.type AS Jenis
          FROM transactions t
          JOIN categories c ON t.category_id = c.category_id
          WHERE t.user_id=@u
          AND (t.transaction_id LIKE @k OR t.amount LIKE @k)";

                adapter = new MySqlDataAdapter(sql, koneksi);
                adapter.SelectCommand.Parameters.AddWithValue("@u", userLoginId);
                adapter.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");

                DataTable hasil = new DataTable();
                adapter.Fill(hasil);

                dgvTransaksi.DataSource = hasil;

                koneksi.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Pencarian: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi.Open();

                string sql =
                @"SELECT t.transaction_id AS ID,
                 t.date AS Tanggal,
                 t.amount AS Jumlah,
                 t.note AS Catatan,
                 c.category_name AS Kategori,
                 c.type AS Jenis
          FROM transactions t
          JOIN categories c ON t.category_id = c.category_id
          WHERE t.user_id = @u
          AND date BETWEEN @d1 AND @d2";

                adapter = new MySqlDataAdapter(sql, koneksi);

                adapter.SelectCommand.Parameters.AddWithValue("@u", userLoginId);
                adapter.SelectCommand.Parameters.AddWithValue("@d1", dtDari.Value.Date);
                adapter.SelectCommand.Parameters.AddWithValue("@d2", dtSampai.Value.Date);

                DataTable filter = new DataTable();
                adapter.Fill(filter);

                dgvTransaksi.DataSource = filter;

                koneksi.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Filter Tanggal: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dgvTransaksi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris data dulu!");
                return;
            }

            int id = Convert.ToInt32(dgvTransaksi.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Yakin ingin menghapus?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                koneksi.Open();

                string sql = "DELETE FROM transactions WHERE transaction_id=@id";
                perintah = new MySqlCommand(sql, koneksi);
                perintah.Parameters.AddWithValue("@id", id);
                perintah.ExecuteNonQuery();

                koneksi.Close();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Hapus: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvTransaksi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data dulu.");
                return;
            }

            int id = Convert.ToInt32(dgvTransaksi.SelectedRows[0].Cells["ID"].Value);

            EditTransaksi edit = new EditTransaksi(id);
            edit.ShowDialog();

            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(userLoginId);
            dashboard.Show();
            this.Hide();
        }

        private void Transaksi_Load(object sender, EventArgs e)
        {
            LoadKategori();
            LoadData();
        }
    }
}
