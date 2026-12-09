using Smykkeskrin.Pages;
using Smykkeskrin.model;
using Smykkeskrin.Repo;
using System.Collections.Generic;
using Smykkeskrin.Model;

namespace Smykkeskrin.Service;

public class JewleryService
{
    private readonly IJewleryRepository _jewleryRepository;
   

    public JewleryService(IJewleryRepository jewleryRepository)
    {
        _jewleryRepository = jewleryRepository;
    }
    
    public List<Jewlery> GetJewleries()
    {
        return _jewleryRepository.GetJewleries();
    }
    
    // her skal angives id for at finde/se smykket

    public Jewlery GetJewleryById(string jewleryId)
    {
        if (string.IsNullOrWhiteSpace(jewleryId))
        {
            throw new Exception("Du skal angive et id.");
        }

        return _jewleryRepository.GetJewleryById(jewleryId);
    }
    
    // det samme som update

    public void AddJewlery(Jewlery jewlery)
    {
        if (jewlery == null)
        {
            throw new Exception("Smykket mangler.");
        }

        if (string.IsNullOrWhiteSpace(jewlery.Name))
        {
            throw new Exception("Smykket skal have et navn.");
        }

        if (jewlery.Price < 0)
        {
            throw new Exception("Prisen må ikke være negativ.");
        }

        _jewleryRepository.AddJewlery(jewlery);
    }
    // opdatere smykket hvis den er 0 er det ugyldigt, den skal have et navn, og pris 

    public void UpdateJewlery(Jewlery jewlery)
    {
        if (jewlery == null || jewlery.Jewleryid <= 0)
        {
            throw new Exception("Ugyldigt smykke.");
        }

        if (string.IsNullOrWhiteSpace(jewlery.Name))
        {
            throw new Exception("Smykket skal have et navn.");
        }

        if (jewlery.Price < 0)
        {
            throw new Exception("Prisen må ikke være negativ.");
        }

        _jewleryRepository.UpdateJewlery(jewlery);
    }
    
    // hvis der ikke er noget smykke kan det ikke slettes

    public void DeleteJewlery(Jewlery jewlery)
    {
        if (jewlery == null)
        {
            throw new Exception("Smykket mangler.");
        }

        _jewleryRepository.DeleteJewlery(jewlery);
    }

    public void AddJewleryToUser(int userId, int jewelryId)
    {
        List<Jewlery> existingJewlery = GetJewleryByUserId(userId);
        foreach (Jewlery jew in existingJewlery)
        {
            if (jew.Jewleryid == jewelryId)
            {
                return;
            }
        }
        // Eksempel: kald din repository-metode, der indsætter i UserJewlery
        _jewleryRepository.AddJewleryToUser(userId, jewelryId);
    }
    public List<Jewlery> GetJewleryByUserId(int userId)
    {
        return _jewleryRepository.GetJewleryByUserId(userId);
    }
    
    public void RemoveJewleryFromUser(int userId, int jewleryId)
    {
        _jewleryRepository.RemoveJewleryFromUser(userId, jewleryId);
    }

    public List<Jewlery> GetAll()
    {
        throw new NotImplementedException();
    }
    
    public List<Jewlery> FilterJewlery(Jewlery.JewleryType? type, List<string>? materials, List<string>? brands, double? maxPrice)
    {
        List<Jewlery> allJewlery = _jewleryRepository.GetJewleries();
        List<Jewlery> filteredResult = new List<Jewlery>();

        foreach (Jewlery jewlery in allJewlery)
        {
            // 1. Tjek kategori (hvis en kategori er valgt, og smykket IKKE har den type -> spring over)
            if (type != null && jewlery.Type != type)
            {
                continue;
            }

            // 2. Tjek materiale (hvis der er valgt materialer, og smykkets materiale IKKE er på listen -> spring over)
            if (materials != null && materials.Count > 0 && !materials.Contains(jewlery.Material))
            {
                continue;
            }

            // 3. Tjek mærke (hvis der er valgt mærker, og smykkets mærke IKKE er på listen -> spring over)
            if (brands != null && brands.Count > 0 && !brands.Contains(jewlery.Brand))
            {
                continue;
            }

            // 4. Tjek maks. pris (hvis der er valgt en pris, og smykket er dyrere -> spring over)
            if (maxPrice != null && jewlery.Price > maxPrice.Value)
            {
                continue;
            }

            // Hvis smykket bestod alle tjek ovenfor, tilføjer vi det til resultatlisten!
            filteredResult.Add(jewlery);
        }

        return filteredResult;
    }
}
   
    

