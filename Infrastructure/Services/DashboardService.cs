using System;
using Domain.DTOs.Dashboard;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class DashboardService(DataContext _context)
{
public async Task<DashboardStatisticsDto> GetStatisticAsync()
    {
        var totalProducts = await _context.Products.CountAsync();

        var salesStats = await _context.Sales
            .Include(s => s.Product)
            .GroupBy(s => 1)
            .Select(g => new
            {
                TotalSales = g.Count(),
                TotalRevenue = g.Sum(s => s.Product.Price * s.QuantitySold)
            })
            .FirstOrDefaultAsync();

        return new DashboardStatisticsDto
        {
            TotalProducts = totalProducts,
            TotalSales = salesStats?.TotalSales ?? 0,
            TotalRevenue = salesStats?.TotalRevenue ?? 0
        };
}
}
