using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Models;

namespace _1._8_Tugas_Mandiri_Roihan_Nadzif_242410102028.Controllers
{
    public class KelasController : Controller
    {
        private string __constr;

        public KelasController(IConfiguration configuration)
        {
            __constr = configuration.GetConnectionString("koneksi");
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("api/kelas")]
        public ActionResult<IEnumerable<Kelas>> ListKelas()
        {
            KelasContext context = new KelasContext(__constr);
            List<Kelas> listKelas = context.ListKelas();
            return Ok(listKelas);
        }

        [HttpGet("api/kelas/{id_kelas}"), Authorize]
        public ActionResult<Kelas> GetKelasById(int id_kelas)
        {
            KelasContext context = new KelasContext(__constr);
            Kelas kelas = context.getKelasById(id_kelas);
            if (kelas == null) return NotFound();
            return Ok(kelas);
        }

        [HttpPost("api/kelas_auth"), Authorize]
        public ActionResult<IEnumerable<Kelas>> ListKelasWithAuth()
        {
            KelasContext context = new KelasContext(__constr);
            List<Kelas> listKelas = context.ListKelas();
            return Ok(listKelas);
        }

        [HttpPost("api/kelas"), Authorize(Roles = "admin")]
        public ActionResult<Kelas> AddKelas([FromBody] Kelas kelas)
        {
            KelasContext context = new KelasContext(__constr);
            context.addKelas(kelas);
            return CreatedAtAction(nameof(GetKelasById), new { id_kelas = kelas.id_kelas }, kelas);
        }

        [HttpPut("api/kelas/{id_kelas}"), Authorize(Roles = "admin")]
        public ActionResult<Kelas> UpdateKelas(int id_kelas, [FromBody] Kelas kelas)
        {
            KelasContext context = new KelasContext(__constr);
            var existedKelas = context.getKelasById(id_kelas);
            if (existedKelas == null)
            {
                return NotFound();
            }
            context.updateKelas(id_kelas, kelas);
            return NoContent();
        }

        [HttpDelete("api/kelas/{id_kelas}"), Authorize(Roles = "admin")]
        public ActionResult<Kelas> DeleteKelas(int id_kelas)
        {
            KelasContext context = new KelasContext(__constr);
            var existedKelas = context.getKelasById(id_kelas);
            if (existedKelas == null)
            {
                return NotFound();
            }
            context.deleteKelas(id_kelas);
            return NoContent();
        }
    }
}
