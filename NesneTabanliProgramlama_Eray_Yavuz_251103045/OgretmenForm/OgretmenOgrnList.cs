using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.OgretmenForm
{
    public partial class OgretmenOgrnList : Form
    {
        public OgretmenOgrnList()
        {
            InitializeComponent();
        }

        private void OgretmenOgrnList_Load(object sender, EventArgs e)
        {
            Listele("");
        }

        public void Listele(string aramaMetni)
        {
            try
            {
                string sorgu;
                if (string.IsNullOrWhiteSpace(aramaMetni))
                {
                    sorgu = "SELECT Ad, Soyad, Bolum, TC FROM Ogrenciler";
                }
                else
                {
                                                            sorgu = $@"SELECT Ad, Soyad, Bolum, TC 
                       FROM Ogrenciler 
                       WHERE Ad LIKE '%{aramaMetni}%' 
                       OR TC LIKE '%{aramaMetni}%'";
                }

                dgvOgrenciler.DataSource = Veri.Getir(sorgu);
                dgvOgrenciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama sırasında bir hata oluştu: " + ex.Message);
            }
        }

        private void txtOgrenciAra_TextChanged(object sender, EventArgs e)
        {
            Listele(txtOgrenciAra.Text);
        }
    }
}
