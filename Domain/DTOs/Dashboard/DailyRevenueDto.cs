using System;

namespace Domain.DTOs.Dashboard;

public class DailyRevenueDto
{
    public DateTime Date { get; set; }
    public decimal TotalRevenue { get; set; }
}
