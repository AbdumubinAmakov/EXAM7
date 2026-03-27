using System;
using Domain.DTOs.Sale;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Webapi.Controller;

[ApiController]
[Route("api/[controller]")]
public class SalesController(ISaleService _saleService) : ControllerBase
{
    // GET /api/sales
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sales = await _saleService.GetAllAsync();
        return Ok(sales);
    }

    // GET /api/sales/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var sale = await _saleService.GetByIdAsync(id);

            if (sale is null)
                return NotFound($"Sale with id {id} not found");

            return Ok(sale);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET /api/sales/by-date?fromDate=2025-04-01&toDate=2025-04-15
    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        try
        {
            var sales = await _saleService.GetByDateAsync(fromDate, toDate);
            return Ok(sales);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET /api/sales/top-products
    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts()
    {
        var topProducts = await _saleService.GetTopProductsAsync();
        return Ok(topProducts);
    }

    // POST /api/sales
    [HttpPost]
    public async Task<IActionResult> Create(SaleCreateDto dto)
    {
        try
        {
            var sale = await _saleService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // PUT /api/sales/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SaleUpdateDto dto)
    {
        try
        {
            var sale = await _saleService.UpdateAsync(id, dto);
            return Ok(sale);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // DELETE /api/sales/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _saleService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
