using LoginRagister.DbHelperr;
using LoginRagister.Models;
using LoginRagister.Services;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Org.BouncyCastle.Crypto.Generators;

namespace LoginRagister.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbHelper _db;
        private readonly GenerateToken _generateToken;

        public AccountController(DbHelper db, GenerateToken generateToken)
        {
            _db = db;
            _generateToken = generateToken;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User model)
        {
            using (var conn = _db.GetConnection())
            {
               conn.Open();
               var cmd= new NpgsqlCommand("Call sp_register_user(@name,@email,@pass)", conn);
               //cmd.Parameters.AddWithValue("id", model.Id);
                cmd.Parameters.AddWithValue("@name",model.FullName);
                cmd.Parameters.AddWithValue("@email", model.Email);
                cmd.Parameters.AddWithValue("@pass", BCrypt.Net.BCrypt.HashPassword(model.Password));
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Login", "Account");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email and Password are required";
                return View(); // same login page return karo
            }

            User user = null;

            using (var conn = _db.GetConnection())
            {
                conn.Open();

                var cmd = new NpgsqlCommand("SELECT * FROM sp_login_user(@email)", conn);

                cmd.Parameters.AddWithValue("@email", email);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    user = new User
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        Password = reader.GetString(3),
                        Role = reader.GetString(4)
                    };
                }
            }

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                var token = _generateToken.GenerateJwtToken(user);
                Response.Cookies.Append("JWToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false, 
                    SameSite = SameSiteMode.Lax
                });

                HttpContext.Session.SetString("JWToken", token);

                HttpContext.Session.SetString("User", user.FullName);
                HttpContext.Session.SetString("Role", user.Role);

                if (user.Role == "Admin")
                    return RedirectToAction("AdminDashboard", "Admin");

                return RedirectToAction("Employee", "EmployeeDashboard");
            }

            ViewBag.Error = "Invalid credentials";

            return View();
        }
        public IActionResult AdminDashboard()
        {
            return View();
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
