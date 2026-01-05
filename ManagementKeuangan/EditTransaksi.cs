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
    public partial class EditTransaksi : Form
    {
        private int transaksiId;

        // Constructor untuk Designer
        public EditTransaksi()
        {
            InitializeComponent();
        }

        // Constructor untuk menerima ID transaksi
        public EditTransaksi(int id)
        {
            InitializeComponent();
            transaksiId = id;
            LoadDetail(id);
        }


        private void LoadDetail(int id)
        {
            string sql = @"SELECT t.*, c.category_name
                       FROM transactions t
                       JOIN categories c ON t.category_id = c.category_id
                       WHERE transaction_id = @id";

            MySqlConnection koneksi = new MySqlConnection("server=localhost; database=finance_app; username=root; password=;");
            MySqlCommand cmd = new MySqlCommand(sql, koneksi);
            cmd.Parameters.AddWithValue("@id", id);

            koneksi.Open();
            var dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                dtTanggal.Value = Convert.ToDateTime(dr["date"]);
                txtJumlah.Text = dr["amount"].ToString();
                txtCatatan.Text = dr["note"].ToString();
                cmbKategori.SelectedValue = dr["category_id"];
            }

            koneksi.Close();
        }



        private void EditTransaksi_Load(object sender, EventArgs e)
        {

        }
    }
}
