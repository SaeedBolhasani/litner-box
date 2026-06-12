using System.Security.Claims;
using LitnerBox.Core.Models;
using LitnerBox.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LitnerBox.Api.Controllers;

[ApiController]
[Route("api/cards")]
[Authorize]
public class CardsController : ControllerBase
{
    private readonly ICardService _cardService;

    public CardsController(ICardService cardService)
    {
        _cardService = cardService;
    }

    [HttpGet("deck/{deckId}")]
    public async Task<IActionResult> GetByDeckId(Guid deckId)
    {
        var userId = GetUserId();
        var cards = await _cardService.GetByDeckIdAsync(deckId, userId);
        return Ok(cards);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();
        var card = await _cardService.GetByIdAsync(id, userId);
        if (card == null)
            return NotFound();
        return Ok(card);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCardRequest request)
    {
        var userId = GetUserId();
        var card = await _cardService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = card.Id }, card);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCardRequest request)
    {
        var userId = GetUserId();
        var card = await _cardService.UpdateAsync(id, request, userId);
        return Ok(card);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        await _cardService.DeleteAsync(id, userId);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(claim!);
    }
}
