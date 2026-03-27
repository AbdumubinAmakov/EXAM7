using System;
using Domain.DTOs.Supplier;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Webapi.Controller;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController(ISupplierService _supplierService) : ControllerBase
{
    // GET /api/suppliers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _supplierService.GetAllAsync();
        return Ok(suppliers);
    }

    // GET /api/suppliers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var supplier = await _supplierService.GetByIdAsync(id);

            if (supplier is null)
                return NotFound($"Supplier with id {id} not found");

            return Ok(supplier);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET /api/suppliers/with-products
    [HttpGet("with-products")]
    public async Task<IActionResult> GetWithProducts()
    {
        var suppliers = await _supplierService.GetWithProductsAsync();
        return Ok(suppliers);
    }

    // POST /api/suppliers
    [HttpPost]
    public async Task<IActionResult> Create(SupplierCreateDto dto)
    {
        try
        {
            var supplier = await _supplierService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // PUT /api/suppliers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SupplierUpdateDto dto)
    {
        try
        {
            var supplier = await _supplierService.UpdateAsync(id, dto);
            return Ok(supplier);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // DELETE /api/suppliers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _supplierService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
