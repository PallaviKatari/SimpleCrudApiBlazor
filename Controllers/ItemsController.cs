using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleCrudApi.Data;
using SimpleCrudApi.Models;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly DataContext _context;

    public ItemsController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = await _context.Items.ToListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Item item)
    {
        _context.Items.Add(item);
        await _context.SaveChangesAsync();
        return Ok(item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Item updatedItem)
    {
        if (id != updatedItem.Id)
            return BadRequest("ID mismatch");

        var existingItem = await _context.Items.FindAsync(id);

        if (existingItem == null)
            return NotFound();

        existingItem.Name = updatedItem.Name;
        existingItem.Description = updatedItem.Description;

        await _context.SaveChangesAsync();

        return Ok(existingItem);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null) return NotFound();
        _context.Items.Remove(item);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
