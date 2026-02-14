using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Role_Based_Authentication.Data;
using Role_Based_Authentication.Models;
using System.Security.Claims;

namespace Role_Based_Authentication.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController (AppDbContext context)
        {
           _context = context;
        }
        public async Task<IActionResult> AddToCart(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItem = await _context.Cart.FirstOrDefaultAsync(p => p.ProductId == id && p.UserId == userId);
            if (cartItem == null)
            {
                Cart cart = new Cart
                {
                    ProductId = id,
                    UserId = userId,
                    Quantity = 1
                };
               await _context.Cart.AddAsync(cart);
            }
            else
            {
                cartItem.Quantity += 1;
            }
           await _context.SaveChangesAsync();
            return RedirectToAction("Shop","Products");
        }
        public async Task<IActionResult> Cart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _context.Cart
           .Include(c => c.Products)
           .Where(c => c.UserId == userId)
           .ToListAsync();
            return View(cart);
        }


        public async  Task<IActionResult> Increase(int id)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItem = await _context.Cart
       .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
            if (cartItem == null)
            {
                return NotFound();
            }

            cartItem.Quantity += 1;
           await _context.SaveChangesAsync();
            return RedirectToAction("Cart");

        }
        public async  Task<IActionResult> Decrease(int id)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItem = await _context.Cart
       .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
            if (cartItem == null)
            {
                return NotFound();
            }

            if(cartItem.Quantity > 1)
            {
                cartItem.Quantity -= 1;

            }
            else
            {
                _context.Cart.Remove(cartItem);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Cart");

        }

        public async Task<IActionResult> Remove(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItem = await _context.Cart
       .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if(cartItem != null)
            {
                _context.Cart.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Cart");
        }
    }
}
