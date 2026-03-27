using System;
using Domain.DTOs.StockAdjustment;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Webapi.Controller;

[ApiController]
[Route("api/[controller]")]
public class StockAdjustmentsController(IStockAdjustmentService _stockAdjustmentService) : ControllerBase
{
    // GET /api/stockadjustments
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var adjustments = await _stockAdjustmentService.GetAllAsync();
        return Ok(adjustments);
    }

    // GET /api/stockadjustments/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var adjustment = await _stockAdjustmentService.GetByIdAsync(id);

            if (adjustment is null)
                return NotFound($"StockAdjustment with id {id} not found");

            return Ok(adjustment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET /api/stockadjustments/history?productId=1
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] int productId)
    {
        try
        {
            var adjustments = await _stockAdjustmentService.GetHistoryByProductIdAsync(productId);
            return Ok(adjustments);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // POST /api/stockadjustments
    [HttpPost]
    public async Task<IActionResult> Create(StockAdjustmentCreateDto dto)
    {
        try
        {
            var adjustment = await _stockAdjustmentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = adjustment.Id }, adjustment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // PUT /api/stockadjustments/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, StockAdjustmentUpdateDto dto)
    {
        try
        {
            var adjustment = await _stockAdjustmentService.UpdateAsync(id, dto);
            return Ok(adjustment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // DELETE /api/stockadjustments/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _stockAdjustmentService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}