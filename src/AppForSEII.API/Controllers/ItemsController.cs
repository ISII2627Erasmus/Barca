using AppForSEII.API.Data;
using AppForSEII.API.DTOs.ItemDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ItemsController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(List<ItemsForPurchaseDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<ItemsForPurchaseDTO>>>
        GetItemsForPurchase([FromQuery] Gender? gender, [FromQuery] string? sportName, [FromQuery] string? _name)
    {
        var sportNameFilter = string.IsNullOrWhiteSpace(sportName) ? null: sportName;

        var items = await context.Items.AsNoTracking().Where(item => item.QuantityAvailableForPurchase > 0 && (!gender.HasValue || item.Gender == gender)
            && (sportNameFilter == null || item.Sport.Name == sportNameFilter) && (_name == null || item.Name.StartsWith(_name)))
            .OrderBy(item => item.Gender)
            .ThenBy(item => item.Name)
            .Select(item => new ItemsForPurchaseDTO(
                item.Id,
                item.Name,
                item.Brand,
                item.Price,
                item.RecommendedAge,
                item.Gender,
                item.Size,
                item.Sport.Name,
                item.QuantityAvailableForPurchase))
            .ToListAsync();

        return Ok(items);
    }
}
