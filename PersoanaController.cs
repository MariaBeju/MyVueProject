using MariaBejuApp.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersoanaController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public PersoanaController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        // GET: api/Persoana
        [HttpGet]
        public JsonResult Get()
        {
            string query = "SELECT Id, Nume, Prenume, Adresa, Email, Poza FROM dbo.Persoana";
            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;

            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                using SqlCommand myCommand = new SqlCommand(query, myCon);
                myCon.Open();
                SqlDataReader reader = myCommand.ExecuteReader();
                table.Load(reader);
                reader.Close();
            }

            return new JsonResult(table);
        }

        // POST: api/Persoana
        [HttpPost]
        public IActionResult Post([FromBody] Persoana persoana)
        {
            if (string.IsNullOrWhiteSpace(persoana.Poza))
                persoana.Poza = "Anonymous.png";

            string query = @"
                INSERT INTO dbo.Persoana (Nume, Prenume, Adresa, Email, Poza)
                VALUES (@Nume, @Prenume, @Adresa, @Email, @Poza)";

            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;

            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                using SqlCommand myCommand = new SqlCommand(query, myCon);
                myCommand.Parameters.AddWithValue("@Nume", persoana.Nume);
                myCommand.Parameters.AddWithValue("@Prenume", persoana.Prenume);
                myCommand.Parameters.AddWithValue("@Adresa", persoana.Adresa);
                myCommand.Parameters.AddWithValue("@Email", persoana.Email);
                myCommand.Parameters.AddWithValue("@Poza", persoana.Poza);

                myCon.Open();
                myCommand.ExecuteNonQuery();
            }

            return Ok("Persoană adăugată cu succes!");
        }

        // PUT: api/Persoana/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Persoana persoana)
        {
            if (string.IsNullOrWhiteSpace(persoana.Poza))
                persoana.Poza = "Anonymous.png";

            string query = @"
                UPDATE dbo.Persoana
                SET Nume = @Nume,
                    Prenume = @Prenume,
                    Adresa = @Adresa,
                    Email = @Email,
                    Poza = @Poza
                WHERE Id = @Id";

            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;

            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                using SqlCommand myCommand = new SqlCommand(query, myCon);
                myCommand.Parameters.AddWithValue("@Id", id);
                myCommand.Parameters.AddWithValue("@Nume", persoana.Nume);
                myCommand.Parameters.AddWithValue("@Prenume", persoana.Prenume);
                myCommand.Parameters.AddWithValue("@Adresa", persoana.Adresa);
                myCommand.Parameters.AddWithValue("@Email", persoana.Email);
                myCommand.Parameters.AddWithValue("@Poza", persoana.Poza);

                myCon.Open();
                myCommand.ExecuteNonQuery();
            }

            return Ok("Persoană actualizată cu succes!");
        }

        // DELETE: api/Persoana/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            string query = "DELETE FROM dbo.Persoana WHERE Id = @Id";
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;

            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                using SqlCommand myCommand = new SqlCommand(query, myCon);
                myCommand.Parameters.AddWithValue("@Id", id);
                myCon.Open();
                myCommand.ExecuteNonQuery();
            }

            return Ok("Persoană ștearsă cu succes!");
        }

        // POST: api/Persoana/SalveazaPoza
        [HttpPost("SalveazaPoza")]
        public async Task<IActionResult> SalveazaPoza()
        {
            try
            {
                var httpRequest = Request.Form;
                var postedFile = httpRequest.Files[0];

                if (postedFile == null || postedFile.Length == 0)
                    return BadRequest("Fișier invalid");

                string fileName = Path.GetFileName(postedFile.FileName);
                string folderPath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "Photos");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fullPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await postedFile.CopyToAsync(stream);
                }

                return Ok(fileName);
            }
            catch
            {
                return Ok("Anonymous.png");
            }
        }
    }
}
