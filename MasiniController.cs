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
    public class MasiniController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public MasiniController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        // GET: /Masini
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public JsonResult Get()
        {
            string query = @"SELECT Id, Marca, Model, An, Motor, Poza FROM dbo.Masini";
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

        // POST: /Masini
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public JsonResult Post(Masini masina)
        {
            string query = @"
                INSERT INTO dbo.Masini (Marca, Model, An, Motor, Poza)
                VALUES (@Marca, @Model, @An, @Motor, @Poza)";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;

            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@Marca", masina.Marca);
                    myCommand.Parameters.AddWithValue("@Model", masina.Model);
                    myCommand.Parameters.AddWithValue("@An", masina.An);
                    myCommand.Parameters.AddWithValue("@Motor", masina.Motor);
                    myCommand.Parameters.AddWithValue("@Poza", masina.Poza);

                    SqlDataReader myReader = myCommand.ExecuteReader();
                    table.Load(myReader);
                    myReader.Close();
                }
            }

            return new JsonResult("Mașină adăugată cu succes!");
        }

        // PUT: /Masini/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public JsonResult Put(int id, Masini masina)
        {
            string query = @"
                UPDATE dbo.Masini
                SET Marca = @Marca,
                    Model = @Model,
                    An = @An,
                    Motor = @Motor,
                    Poza = @Poza
                WHERE Id = @Id";

            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("BMAppCon")!;

            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@Id", id);
                    myCommand.Parameters.AddWithValue("@Marca", masina.Marca);
                    myCommand.Parameters.AddWithValue("@Model", masina.Model);
                    myCommand.Parameters.AddWithValue("@An", masina.An);
                    myCommand.Parameters.AddWithValue("@Motor", masina.Motor);
                    myCommand.Parameters.AddWithValue("@Poza", masina.Poza);

                    SqlDataReader myReader = myCommand.ExecuteReader();
                    table.Load(myReader);
                    myReader.Close();
                }
            }

            return new JsonResult("Mașină actualizată cu succes!");
        }

        // DELETE: /Masini/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public JsonResult Delete(int id)
        {
            string query = @"DELETE FROM dbo.Masini WHERE Id = @Id";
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

            return new JsonResult("Mașină ștearsă cu succes!");
        }

        // POST: /Masini/SalveazaPoza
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
