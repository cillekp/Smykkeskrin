using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Smykkeskrin.model;
using Smykkeskrin.Model;
using Smykkeskrin.Pages;

namespace Smykkeskrin.Repo;

public class JewleryRepository : IJewleryRepository
{
    private readonly string _connectionstring;
    public JewleryRepository(IConfiguration configuration)
    {
        _connectionstring = configuration.GetConnectionString("DefaultConnection");
    }
    public void AddJewleryToUser(Jewlery jewlery)
    {
        throw new NotImplementedException();
    }

    public void AddJewlery(Jewlery jewlery)
    {
        throw new NotImplementedException();
    }

    public void DeleteJewlery(Jewlery jewlery)
    {
        throw new NotImplementedException();
    }

    public void UpdateJewlery(Jewlery jewlery)
    {
        throw new NotImplementedException();
    }

    public Jewlery GetJewlery(string jewleryId)
    {
        throw new NotImplementedException();
    }

    public Jewlery GetJewleryById(string jewleryId)
    {
        throw new NotImplementedException();
    }
    
    public List<Jewlery> GetJewleries()
    {
        var Jewleries = new List<Jewlery>();
        string sql = "SELECT jewleryId, Name, Material, Brand, Price, isActive, imgPth,type FROM Jewlery";
       
        using (SqlConnection connection = new SqlConnection(_connectionstring))
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Jewlery jewlery = new Jewlery()
                        {
                            Jewleryid = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Material = reader.GetString(2),
                            Brand = reader.GetString(3),
                            Price = reader.GetDouble(4),
                            IsActive = reader.GetBoolean(5),
                            ImgPth= reader.GetString(6),
                            Type = (Jewlery.JewleryType)reader.GetInt32(7),
                        };
                        Jewleries.Add(jewlery);
                    }
                }
            }
        }
        return Jewleries;
    }
    
    public void AddJewleryToUser(int userId, int jewleryId)
    {
        string sql = "INSERT INTO UserJewlery (UserId, JewleryId) VALUES (@userId, @jewleryId)";
        using (SqlConnection connection = new SqlConnection(_connectionstring))
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                command.Parameters.AddWithValue("@jewleryId", jewleryId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }

    public List<Jewlery> GetJewleryByUserId(int userId)
    {
        List<Jewlery> userJewleries = new List<Jewlery>();
        // select alt fra jewlery og inner join 
        string sql = "select j.* from Jewlery j INNER JOIN userJewlery uj ON j.JewleryId = uj.JewleryId WHERE uj.UserId = @userId";

        using (SqlConnection connection = new SqlConnection(_connectionstring))
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Jewlery jewlery = new Jewlery
                        {
                            Jewleryid = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Material = reader.GetString(2),
                            Brand = reader.GetString(3),
                            Price = reader.GetDouble(4),
                            IsActive = reader.GetBoolean(5),
                            ImgPth = reader.GetString(6),
                            Type = (Jewlery.JewleryType)reader.GetInt32(7),
                        };
                        userJewleries.Add(jewlery);
                    }
                        
                }
            }
        }
        return userJewleries;
    }

    public void RemoveJewleryFromUser(int userId, int jewleryId)
    {
        string sql = "DELETE FROM UserJewlery WHERE UserId = @userId AND Jewleryid = @jewleryId";

        using (SqlConnection connection = new SqlConnection(_connectionstring))
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                command.Parameters.AddWithValue("@jewleryId", jewleryId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}