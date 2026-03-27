using System;
using Domain.DTOs.Dashboard;

namespace Infrastructure.Interface;

public interface IDashboardService
{
    Task<DashboardStatisticsDto> GetStatisticAsync();
}
