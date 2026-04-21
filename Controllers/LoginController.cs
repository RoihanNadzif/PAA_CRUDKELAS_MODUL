using Microsoft.AspNetCore.Mvc;
using _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Models;

namespace _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Controllers
{
    public class LoginController : Controller
    {
        private string __constr;
        private IConfiguration __config;

        public LoginController(IConfiguration configuration)
        {
            __config = configuration;
            __constr = configuration.GetConnectionString("koneksi");
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost("api/Login")]
        public IEnumerable<Login> LoginUser(string namaUser, string password)
        {
            LoginContext context = new LoginContext(this.__constr);
            List<Login> listLogin = context.Authentifikasi(namaUser, password, __config);
            return listLogin.ToArray();
        }
    }
}