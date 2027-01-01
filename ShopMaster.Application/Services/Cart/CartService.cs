using System;
using ShopMaster.Application.Common.Exceptions;
using ShopMaster.Application.DTOs.Carts;
using ShopMaster.Application.Repositories;

namespace ShopMaster.Application.Services.Cart;

public class CartService( ICartRepository cartRepository,
    ICartItemRepository cartItemRepository,
    IProductRepository productRepository) : ICartService
{
    
    public async Task<CartResponseDto> AddItemAsync(Guid userId, AddCartItemRequestDTO dto)
    {
        var product = await productRepository.GetByIdAsync(dto.ProductId)
            ?? throw new NotFoundException("Product not found.");

        if (!product.IsActive)
            throw new BadRequestException("Product is not available.");

        var cartId = await GetOrCreateCartIdAsync(userId);

        var existingItem = await cartItemRepository.GetByCartIdAndProductIdAsync(cartId, dto.ProductId);
        var newQuantity = (existingItem?.Quantity ?? 0) + dto.Quantity;

        if (newQuantity > product.Stock)
            throw new BadRequestException("Requested quantity exceeds available stock.");

        if (existingItem is not null)
        {
            existingItem.Quantity = newQuantity;
            await cartItemRepository.UpdateAsync(existingItem);
        }
        else
        {
            await cartItemRepository.AddAsync(new Domain.Entities.CartItem
            {
                CartId = cartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            });
        }

        var cart = await cartRepository.GetByUserIdAsync(userId);
        return MapToResponse(cart!);
    }

    private async Task<Guid> GetOrCreateCartIdAsync(Guid userId)
    {
        var cart = await cartRepository.GetByUserIdAsync(userId);
        if (cart is not null)
            return cart.Id;

        var newCart = new Domain.Entities.Cart { UserId = userId };
        await cartRepository.AddAsync(newCart);
        return newCart.Id;
    }


    public async Task<CartResponseDto?> GetByUserIdAsync(Guid userId)
    {
        var cart = await cartRepository.GetByUserIdAsync(userId);
        return cart is null ? null : MapToResponse(cart);
    }

    public async Task<CartResponseDto> RemoveItemAsync(Guid userId, Guid productId)
    {
        var cart = await cartRepository.GetByUserIdAsync(userId)
        ?? throw new NotFoundException("Cart not found.");

        var existingItem = await cartItemRepository.GetByCartIdAndProductIdAsync(cart.Id, productId);
        if (existingItem is null)
            throw new NotFoundException("Cart item not found.");

        await cartItemRepository.DeleteAsync(existingItem);

        var updatedCart = await cartRepository.GetByUserIdAsync(userId);
        return MapToResponse(updatedCart!);
    }

    public async Task<CartResponseDto> UpdateItemQuantityAsync(Guid userId, Guid productId, UpdateCartItemRequestDTO dto)
    {
         var cart = await cartRepository.GetByUserIdAsync(userId)
        ?? throw new NotFoundException("Cart not found.");

        var existingItem = await cartItemRepository.GetByCartIdAndProductIdAsync(cart.Id, productId);
        if (existingItem is null)
            throw new NotFoundException("Cart item not found.");

        var product = await productRepository.GetByIdAsync(productId)
            ?? throw new NotFoundException("Product not found.");

        if (!product.IsActive)
            throw new BadRequestException("Product is not available.");

        if (dto.Quantity > product.Stock)
            throw new BadRequestException("Requested quantity exceeds available stock.");

        existingItem.Quantity = dto.Quantity;
        await cartItemRepository.UpdateAsync(existingItem);

        var updatedCart = await cartRepository.GetByUserIdAsync(userId);
        return MapToResponse(updatedCart!);
    }

    private static CartResponseDto MapToResponse(CartDto cart)
    {
        return new CartResponseDto
        {
            Id = cart.Id,
            Items = cart.Items,
            TotalItems = cart.Items.Sum(i => i.Quantity),
            TotalPrice = cart.Items.Sum(i => i.UnitPrice * i.Quantity)
        };
    }
}
