using MariaBejuApp.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdusController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public ProdusController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        // GET: /Produs
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public JsonResult Get()
        {
            string query = @"
                            SELECT Id, Denumire, Stoc, Pret, Poza 
                            FROM dbo.Produs";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    SqlDataReader myReader = myCommand.ExecuteReader();
                    table.Load(myReader);
                    myReader.Close();
                }
            }

            return new JsonResult(table);
        }

        // POST: /Produs
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public JsonResult Post(Produs produs)
        {
            string query = @"
                            INSERT INTO dbo.Produs (Denumire, Stoc, Pret, Poza)
                            VALUES (@Denumire, @Stoc, @Pret, @Poza)";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@Denumire", produs.Denumire);
                    myCommand.Parameters.AddWithValue("@Stoc", produs.Stoc);
                    myCommand.Parameters.AddWithValue("@Pret", produs.Pret);
                    myCommand.Parameters.AddWithValue("@Poza", produs.Poza);

                    SqlDataReader myReader = myCommand.ExecuteReader();
                    table.Load(myReader);
                    myReader.Close();
                }
            }

            return new JsonResult("Adăugat cu succes!");
        }

        // PUT: /Produs/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public JsonResult Put(int id, Produs produs)
        {
            string query = @"
                            UPDATE dbo.Produs
                            SET Denumire = @Denumire,
                                Stoc = @Stoc,
                                Pret = @Pret,
                                Poza = @Poza
                            WHERE Id = @Id";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@Id", id); // folosim id-ul din URL
                    myCommand.Parameters.AddWithValue("@Denumire", produs.Denumire);
                    myCommand.Parameters.AddWithValue("@Stoc", produs.Stoc);
                    myCommand.Parameters.AddWithValue("@Pret", produs.Pret);
                    myCommand.Parameters.AddWithValue("@Poza", produs.Poza);

                    SqlDataReader myReader = myCommand.ExecuteReader();
                    table.Load(myReader);
                    myReader.Close();
                }
            }

            return new JsonResult("Actualizat cu succes!");
        }

        // DELETE: /Produs/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public JsonResult Delete(int id)
        {
            string query = @"
                            DELETE FROM dbo.Produs 
                            WHERE Id = @Id";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@Id", id);
                    SqlDataReader myReader = myCommand.ExecuteReader();
                    table.Load(myReader);
                    myReader.Close();
                }
            }

            return new JsonResult("Șters cu succes!");
        }

        // POST: /Produs/SalveazaPoza
        [Route("SalveazaPoza")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public JsonResult SalveazaPoza()
        {
            try
            {
                var httpRequest = Request.Form;
                var postedFile = httpRequest.Files[0];
                string filename = postedFile.FileName;
                var physicalPath = Path.Combine(_env.ContentRootPath, "Photos", filename);

                using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    postedFile.CopyTo(stream);
                }

                return new JsonResult(filename);
            }
            catch
            {
                return new JsonResult("NoImage.jpeg");
            }
        }
    }
}
