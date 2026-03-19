using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInvoice()
        {
            List<Item> items = new List<Item>();

            string connectionString =
            "Server=localhost;Database=InvoiceDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                "SELECT Name, Price FROM InvoiceItems", conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    items.Add(new Item
                    {
                        name = reader["Name"].ToString(),
                        price = Convert.ToDouble(reader["Price"])
                    });
                }
            }

            return Ok(new { items });
        }

        public class Item
        {
            public string name { get; set; }
            public double price { get; set; }
        }
    }
}