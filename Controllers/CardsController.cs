using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrelloCloneAPI.DTOs;
using TrelloCloneAPI.Services;

namespace TrelloCloneAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CardsController : ControllerBase
{
    private readonly ICardService _cardService;

    public CardsController(ICardService cardService)
    {
        _cardService = cardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cards = await _cardService.GetAllAsync();
        return Ok(cards);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var card = await _cardService.GetByIdAsync(id);
        return card is null ? NotFound() : Ok(card);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCardDto dto)
    {
        var card = await _cardService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = card.Id }, card);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCardDto dto)
    {
        var card = await _cardService.UpdateAsync(id, dto);
        return card is null ? NotFound() : Ok(card);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _cardService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
