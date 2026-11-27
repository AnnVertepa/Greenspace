using Greenspace.Data;
using Microsoft.EntityFrameworkCore;

namespace Greenspace.Services;

public class CareTipService
{
    private readonly ApplicationDbContext _context;

    public CareTipService(ApplicationDbContext context)
    {
        _context = context;
    }

    public string Get(string species, string category)
    {
        var tip = _context.PlantTips.FirstOrDefault(t => t.Species == species && t.Category == category);
        
        if (tip == null || string.IsNullOrWhiteSpace(tip.Text))
            return "Администратор пока не добавил рекомендацию для этого растения.";
            
        return tip.Text;
    }
}