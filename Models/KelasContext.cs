using _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Helper;
using Npgsql;

namespace _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Models
{
    public class KelasContext
    {
        private string __constr;
        private string __ErrorMsg;

        public KelasContext(string pConstr)
        {
            __constr = pConstr;
        }

        public List<Kelas> ListKelas()
        {
            List<Kelas> list1 = new List<Kelas>();
            string query = "select id_kelas, nama, nis, ttl, jenis_kelamin, alamat from kelas";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list1.Add(new Kelas()
                    {
                        id_kelas      = int.Parse(reader["id_kelas"].ToString()),
                        nama          = reader["nama"].ToString(),
                        nis           = reader["nis"].ToString(),
                        ttl           = reader["ttl"].ToString(),
                        jenis_kelamin = reader["jenis_kelamin"].ToString(),
                        alamat        = reader["alamat"].ToString()
                    });
                }
                cmd.Dispose();
                db.CloseConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return list1;
        }

        public Kelas getKelasById(int id_kelas)
        {
            string query = "select id_kelas, nama, nis, ttl, jenis_kelamin, alamat from kelas where id_kelas = @id_kelas";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetCommand(query);
                cmd.Parameters.AddWithValue("@id_kelas", id_kelas);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    return new Kelas()
                    {
                        id_kelas      = int.Parse(reader["id_kelas"].ToString()),
                        nama          = reader["nama"].ToString(),
                        nis           = reader["nis"].ToString(),
                        ttl           = reader["ttl"].ToString(),
                        jenis_kelamin = reader["jenis_kelamin"].ToString(),
                        alamat        = reader["alamat"].ToString()
                    };
                }
                cmd.Dispose();
                db.CloseConnection();
                return null;
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
                return null;
            }
        }

        public void addKelas(Kelas kelas)
        {
            string query = "insert into kelas (nama, nis, ttl, jenis_kelamin, alamat) values (@nama, @nis, @ttl, @jenis_kelamin, @alamat)";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetCommand(query);
                cmd.Parameters.AddWithValue("@nama",          kelas.nama);
                cmd.Parameters.AddWithValue("@nis",           kelas.nis);
                cmd.Parameters.AddWithValue("@ttl",           kelas.ttl);
                cmd.Parameters.AddWithValue("@jenis_kelamin", kelas.jenis_kelamin);
                cmd.Parameters.AddWithValue("@alamat",        kelas.alamat);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void updateKelas(int id_kelas, Kelas kelas)
        {
            string query = "update kelas set nama = @nama, nis = @nis, ttl = @ttl, jenis_kelamin = @jenis_kelamin, alamat = @alamat where id_kelas = @id_kelas";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetCommand(query);
                cmd.Parameters.AddWithValue("@nama",          kelas.nama);
                cmd.Parameters.AddWithValue("@nis",           kelas.nis);
                cmd.Parameters.AddWithValue("@ttl",           kelas.ttl);
                cmd.Parameters.AddWithValue("@jenis_kelamin", kelas.jenis_kelamin);
                cmd.Parameters.AddWithValue("@alamat",        kelas.alamat);
                cmd.Parameters.AddWithValue("@id_kelas",      id_kelas);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void deleteKelas(int id_kelas)
        {
            string query = "delete from kelas where id_kelas = @id_kelas";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetCommand(query);
                cmd.Parameters.AddWithValue("@id_kelas", id_kelas);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }
    }
}
