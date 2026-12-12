using System.Collections.Generic;
using Smykkeskrin.model;

namespace Smykkeskrin.Repo;

public interface IUserRepository
{
    void AddUser(User user);
    void UpdateUser(User user);
    void UpdateRole(int id, User.Role role);
    
    List<User> GetAllUsers();
    User? GetUserById(int id);
    void DeleteUser(int id);
}