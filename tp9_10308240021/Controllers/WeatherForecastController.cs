using Microsoft.AspNetCore.Mvc;

namespace tp9_10308240021.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MahasiswaController : ControllerBase
    {
        private static readonly List<Mahasiswa> MahasiswaList =
        [
            new Mahasiswa { Nama = "Aldy Prastyo", Nim = "10308240021" }
        ];

        [HttpGet]
        public ActionResult<IEnumerable<Mahasiswa>> GetAll()
        {
            return Ok(MahasiswaList);
        }

        [HttpGet("{index}")]
        public ActionResult<Mahasiswa> GetByIndex(int index)
        {
            return Ok(MahasiswaList[index]);
        }

        [HttpPost]
        public ActionResult<Mahasiswa> Create(Mahasiswa mahasiswa)
        {
            MahasiswaList.Add(mahasiswa);
            return Ok(mahasiswa);
        }

        [HttpDelete("{index}")]
        public ActionResult Delete(int index)
        {
            MahasiswaList.RemoveAt(index);
            return NoContent();
        }
    }
}
