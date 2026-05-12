using System.Diagnostics;
using DBMS14.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DBMS14.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<Dictionary<string, string>> employees = new List<Dictionary<string, string>>();

            string cs = "Data Source=desktop-9s7hukt;Initial Catalog=dbms14;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM employees", con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    var row = new Dictionary<string, string>
            {
                {"emp_id", dr["emp_id"].ToString()},
                {"emp_name", dr["emp_name"].ToString()},
                {"email", dr["email"].ToString()},
                {"phone", dr["phone"].ToString()},
                {"department", dr["department"].ToString()},
                {"salary", dr["salary"].ToString()}
            };
                    employees.Add(row);
                }
            }

            ViewBag.Employees = employees;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
