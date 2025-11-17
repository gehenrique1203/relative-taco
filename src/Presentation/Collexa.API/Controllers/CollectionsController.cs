using System.Security.Claims;
using Collexa.Domain.Entities;
using Collexa.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Collexa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CollectionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CollectionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET: api/collections
    [HttpGet]
    public async Task<IActionResult> GetCollections()
    {
        var userId = GetUserId();
        var collections = await _context.Collections
            .Where(c => c.UserId == userId)
            .ToListAsync();

        return Ok(collections);
    }

    // GET: api/collections/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCollection(Guid id)
    {
        var userId = GetUserId();
        var collection = await _context.Collections
            .Include(c => c.Items)
            .ThenInclude(i => i.FieldValues)
            .Include(c => c.FieldDefinitions)
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (collection == null)
        {
            return NotFound();
        }

        return Ok(collection);
    }

    // POST: api/collections
    [HttpPost]
    public async Task<IActionResult> CreateCollection([FromBody] Collection collection)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetUserId();
        collection.UserId = userId;
        collection.Id = Guid.NewGuid();

        _context.Collections.Add(collection);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCollection), new { id = collection.Id }, collection);
    }

    // PUT: api/collections/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCollection(Guid id, [FromBody] Collection updatedCollection)
    {
        var userId = GetUserId();
        var collection = await _context.Collections.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (collection == null)
        {
            return NotFound();
        }

        collection.Name = updatedCollection.Name;
        collection.Description = updatedCollection.Description;
        collection.UpdatedAt = DateTime.UtcNow;

        _context.Entry(collection).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/collections/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCollection(Guid id)
    {
        var userId = GetUserId();
        var collection = await _context.Collections.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (collection == null)
        {
            return NotFound();
        }

        _context.Collections.Remove(collection);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
