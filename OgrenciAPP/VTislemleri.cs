using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciAPP
{
    public class VTislemleri
    {
        private readonly SqlConnection _baglanti;

        public VTislemleri()
        {
            // Veritabanı bağlantısı kurulur
            _baglanti = new SqlConnection("Data Source=.;Initial Catalog=OgrenciDB;Integrated Security=true");
        }

        // Bağlantı kapalıysa aç
        private void BaglantiAc()
        {
            if (_baglanti.State == ConnectionState.Closed)
                _baglanti.Open();
        }

        // Bağlantı açıksa kapat
        private void BaglantiKapat()
        {
            if (_baglanti.State == ConnectionState.Open)
                _baglanti.Close();
        }

        // Users tablosundaki tüm verileri DataTable olarak getir
        public DataTable Listele()
        {
            DataTable dt = new DataTable();

            try
            {
                BaglantiAc();

                // SQL sorgusu tanımlanır
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Users", _baglanti);

                // Veriler DataTable içine doldurulur
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                // Hata durumunda log tutulabilir veya mesaj verilebilir
                Console.WriteLine("Listeleme hatası: " + ex.Message);
            }
            finally
            {
                // Her durumda bağlantı kapatılır
                BaglantiKapat();
            }

            return dt;
        }
        public bool Ekle(string _fullname, string _username, string _password, bool _isAktif,  string _gender)
        {
            bool sonuc = false;

            try
            {
                BaglantiAc();

                string sql = "INSERT INTO Users (FullName, Username, Password, isActive, Gender) VALUES (@_fullname, @_username, @_password, @_isAktif, @_gender)";
                SqlCommand komut = new SqlCommand(sql, _baglanti);
                komut.Parameters.AddWithValue("@_fullname", _fullname);
                komut.Parameters.AddWithValue("@_username", _username);
                komut.Parameters.AddWithValue("@_password", _password);
                komut.Parameters.AddWithValue("@_isAktif", _isAktif);
                komut.Parameters.AddWithValue("@_gender", _gender);

                int etkilenen = komut.ExecuteNonQuery();
                sonuc = etkilenen > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kullanıcı ekleme hatası: " + ex.Message);
            }
            finally
            {
                BaglantiKapat();
            }

            return sonuc;
        }

        // 📌 MD5 Şifreleme Fonksiyonu
        public string MD5Sifrele(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] girisBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(girisBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
        

        // 📌 SHA256 Şifreleme Fonksiyonu
        public string SHA256Sifrele(string parola)
        {
            // SHA256 algoritmasıyla şifreleme
            using (SHA256 sha = SHA256.Create())
            {
                byte[] veri = sha.ComputeHash(Encoding.UTF8.GetBytes(parola));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in veri)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }


    }
}
