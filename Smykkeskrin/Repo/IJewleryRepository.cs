using System.Collections.Generic;
using Smykkeskrin.Model;
using Smykkeskrin.Repo;

namespace Smykkeskrin.Repo;

public interface IJewleryRepository
{
    void AddJewlery(Jewlery jewlery);
    
    void DeleteJewlery(Jewlery jewlery);
    
    void UpdateJewlery(Jewlery jewlery);
    
    Jewlery GetJewlery(string jewleryId);
    
    List<Jewlery> GetJewleries();
    
    Jewlery GetJewleryById(string jewleryId);

    void AddJewleryToUser(int userId, int jewelryId);
    
    List<Jewlery> GetJewleryByUserId(int userId);

    void RemoveJewleryFromUser(int userId, int jewleryId);


}