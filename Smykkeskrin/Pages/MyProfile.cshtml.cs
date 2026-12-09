using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Smykkeskrin.model;
using Smykkeskrin.Service;

namespace Smykkeskrin.Pages;

public class MyProfileModel : PageModel
{
    private readonly UserService _userService;
    private readonly string _connectionString;

    public MyProfileModel(UserService userService, IConfiguration configuration)
    {
        _userService = userService;
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        
    }
    
    [BindProperty]
    public string FirstName { get; set; } = string.Empty;

    [BindProperty]
    public string LastName { get; set; } = string.Empty;

    [BindProperty]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string PhoneNumber { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
    public int SavedJewelryCount { get; set; }

    public IActionResult OnGet()
    {
        string? loggedInUsername = User.Identity?.Name ?? HttpContext.Session.GetString("Username");
        if (string.IsNullOrEmpty(loggedInUsername))
        {
            return RedirectToPage("/Login");
        }

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();

            // Hent brugerens eksisterende oplysninger fra Users-tabellen
            // (Tilpas kolonnenavnene hvis de hedder noget lidt andet i jeres Users-tabel)
            string userSql = @"SELECT Id, FirstName, LastName, Username, Email, PhoneNumber 
                               FROM Users 
                               WHERE Username = @Username";

            int userId = 0;

            using (SqlCommand userCommand = new SqlCommand(userSql, connection))
            {
                userCommand.Parameters.AddWithValue("@Username", loggedInUsername);

                using (SqlDataReader reader = userCommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        userId = Convert.ToInt32(reader["Id"]);
                        FirstName = reader["FirstName"]?.ToString() ?? string.Empty;
                        LastName = reader["LastName"]?.ToString() ?? string.Empty;
                        Username = reader["Username"]?.ToString() ?? string.Empty;
                        Email = reader["Email"]?.ToString() ?? string.Empty;
                        PhoneNumber = reader["PhoneNumber"]?.ToString() ?? string.Empty;
                    }
                }
            }

            FullName = string.IsNullOrWhiteSpace($"{FirstName} {LastName}")
                ? Username
                : $"{FirstName} {LastName}";

            // Tæl brugerens gemte smykker
            string countSql = "SELECT COUNT(*) FROM UserJewlery WHERE UserId = @UserId";
            using (SqlCommand countCommand = new SqlCommand(countSql, connection))
            {
                countCommand.Parameters.AddWithValue("@UserId", userId);
                SavedJewelryCount = (int)countCommand.ExecuteScalar();
            }
        }

        return Page();
    }
    
    public IActionResult OnPost()
    {
        string? loggedInUsername = User.Identity?.Name ?? HttpContext.Session.GetString("Username");
        if (string.IsNullOrEmpty(loggedInUsername))
        {
            return RedirectToPage("/Login");
        }

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();

            string updateSql = string.IsNullOrWhiteSpace(Password)
                ? @"UPDATE Users 
                SET FirstName = @FirstName, LastName = @LastName, Username = @Username, Email = @Email, PhoneNumber = @PhoneNumber
                WHERE Username = @CurrentUsername"
                : @"UPDATE Users 
                SET FirstName = @FirstName, LastName = @LastName, Username = @Username, Email = @Email, PhoneNumber = @PhoneNumber, Password = @Password
                WHERE Username = @CurrentUsername";

            using (SqlCommand command = new SqlCommand(updateSql, connection))
            {
                command.Parameters.AddWithValue("@FirstName", FirstName);
                command.Parameters.AddWithValue("@LastName", LastName);
                command.Parameters.AddWithValue("@Username", Username);
                command.Parameters.AddWithValue("@Email", Email);
                command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                command.Parameters.AddWithValue("@CurrentUsername", loggedInUsername);

                if (!string.IsNullOrWhiteSpace(Password))
                {
                    command.Parameters.AddWithValue("@Password", Password);
                }

                command.ExecuteNonQuery();
            }
        }

        // Opdater session hvis brugernavnet blev ændret
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
        {
            HttpContext.Session.SetString("Username", Username);
        }

        return RedirectToPage();
    }


    public IActionResult OnPostUpdateRole()
    {
        int? userid = HttpContext.Session.GetInt32("UserId");
        if (userid == null)
        {
            return RedirectToPage("/Login");
        }
        var loggedInUser = _userService.GetUserById(userid.Value);
        if (loggedInUser == null || loggedInUser.UserRole != model.User.Role.Admin)
        {
            return RedirectToPage("/Login");
        }
        
        //_userService.UpdateRole(User); dont mind it den driller
        
        return RedirectToPage("/MyProfile");
    }
    
    
}

    
