using System;

namespace Domain.DTOs.Dashboard;

public class DashboardStatisticsDto
{
    public int TotalProducts { get; set; }    
    public decimal TotalRevenue { get; set; } 
    public int TotalSales { get; set; }       
}
