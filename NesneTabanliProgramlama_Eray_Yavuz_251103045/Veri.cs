using System; 
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
public static class Veri
{
        private static string mdfYolu = Path.Combine(Application.StartupPath, "OkulDB.mdf");

        private static string yol = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""{mdfYolu}"";Integrated Security=True;Connect Timeout=30";

    public static DataTable Getir(string sorgu)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(yol))
            {
                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veri çekme hatası: " + ex.Message);
            return null;
        }
    }

    public static void Komut(string sorgu)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(yol))
            {
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Komut çalıştırma hatası: " + ex.Message);
        }
    }
}