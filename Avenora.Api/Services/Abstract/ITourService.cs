using Avenora.Api.Models;

namespace Avenora.Api.Services.Abstract;

public interface ITourService
{
    Task<List<Tour>> GetAllTours();
    Task<Tour?> GetTourById(int id); // Sual işarəsi "null ola bilər" deməkdir
    Task<Tour> AddTour(Tour tour);
    Task<bool> DeleteTour(int id); // Bunu əlavə et
}