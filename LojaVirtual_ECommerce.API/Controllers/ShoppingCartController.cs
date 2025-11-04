using Microsoft.AspNetCore.Mvc;
using LojaVirtual_ECommerce.Application.DTOs;
using LojaVirtual_ECommerce.Application.Services;
using System;

namespace LojaVirtual_ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShoppingCartController : ControllerBase
{
    private readonly IShoppingCartService _shoppingCartService;

    public ShoppingCartController(IShoppingCartService shoppingCartService)
    {
        _shoppingCartService = shoppingCartService;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<ShoppingCartDto>> GetCart(Guid userId)
    {
        var cart = await _shoppingCartService.GetByUserIdAsync(userId);
        if (cart == null) return NotFound();

        return Ok(cart);
    }

    [HttpPost("{userId}/items")]
    public async Task<ActionResult> AddItem(Guid userId, CartItemDto item)
    {
        await _shoppingCartService.AddItemAsync(userId, item);
        return NoContent();
    }

    [HttpDelete("{userId}/items/{productId}")]
    public async Task<ActionResult> RemoveItem(Guid userId, Guid productId)
    {
        await _shoppingCartService.RemoveItemAsync(userId, productId);
        return NoContent();
    }

    [HttpDelete("{userId}")]
    public async Task<ActionResult> ClearCart(Guid userId)
    {
        await _shoppingCartService.ClearCartAsync(userId);
        return NoContent();
    }
}
