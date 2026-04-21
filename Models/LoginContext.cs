using _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Helper;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Models
{
    public class LoginContext
    {
        private string __constr;
        private string __ErrorMsg;

        public LoginContext(string p_constr)
        {
            __constr = p_constr;
        }

        public List<Login> Authentifikasi(string p_username, string p_password, IConfiguration p_config)
        {
            List<Login> listLogin = new List<Login>();
            string query = string.Format(@"select k.id_kelas, k.nama, k.alamat,
                                           pp.id_peran, p.nama_peran
                                           from kelas k
                                           inner join peran_person pp on k.id_kelas = pp.id_kelas
                                           inner join peran p on pp.id_peran = p.id
                                           where k.username = '{0}' and k.password = '{1}';",
                                           p_username, p_password);

            sqlDBHelper db = new sqlDBHelper(__constr);
            try
            {
                NpgsqlCommand cmd = db.GetCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    listLogin.Add(new Login()
                    {
                        id_kelas   = int.Parse(reader["id_kelas"].ToString()),
                        nama       = reader["nama"].ToString(),
                        alamat     = reader["alamat"].ToString(),
                        id_peran   = int.Parse(reader["id_peran"].ToString()),
                        nama_peran = reader["nama_peran"].ToString(),
                        token      = GenerateJwtToken(p_username, reader["nama_peran"].ToString(), p_config)
                    });
                }
                cmd.Dispose();
                db.CloseConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return listLogin;
        }

        private string GenerateJwtToken(string namaUser, string peran, IConfiguration pConfig)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(pConfig["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, namaUser),
                new Claim(ClaimTypes.Role, peran)
            };

            var token = new JwtSecurityToken(
                pConfig["Jwt:Issuer"],
                pConfig["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
