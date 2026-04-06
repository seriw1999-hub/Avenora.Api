using Avenora.Api.Data.Context;
using Avenora.Api.Models;
using Avenora.Api.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Avenora.Api.Services.Concrete;

public class TourManager : ITourService
{
    private readonly AppDbContext _context;

    public TourManager(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tour>> GetAllTours()
    {
        return await _context.Tours.ToListAsync();
    }

    // Geri dönüş tipinin yanına ? qoyuruq
    public async Task<Tour?> GetTourById(int id)
    {
        return await _context.Tours.FindAsync(id);
    }

    public async Task<Tour> AddTour(Tour tour)
    {
        await _context.Tours.AddAsync(tour);
        await _context.SaveChangesAsync();
        return tour;
    }

    public async Task<bool> DeleteTour(int id)
    {
        var tour = await _context.Tours.FindAsync(id);
        if (tour == null) return false;

        _context.Tours.Remove(tour);
        await _context.SaveChangesAsync();
        return true;
    }
}