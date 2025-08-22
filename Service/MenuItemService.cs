using BlazorCoffee.Data;
using BlazorCoffee.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorCoffee.Service
{
    public class MenuItemService
    {
        private readonly AppDbContext _context;

        // Constructor must match class name
        public MenuItemService(AppDbContext context)
        {
            _context = context;
        }

        // Fetch all menu items asynchronously
        public async Task<List<MenuItem>> GetMenuItemsAsync()
        {
            return await _context.MenuItems.ToListAsync();
        }

        // Optional: Get menu item by ID
        public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
        {
            return await _context.MenuItems.FindAsync(id);
        }

        // Optional: Add a new menu item
        public async Task AddMenuItemAsync(MenuItem item)
        {
            _context.MenuItems.Add(item);
            await _context.SaveChangesAsync();
        }

        // Optional: Update a menu item
        public async Task UpdateMenuItemAsync(MenuItem item)
        {
            _context.MenuItems.Update(item);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteMenuItemAsync(MenuItem item)
        {
            _context.MenuItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task ClearAsync()
        {
            var allItems = _context.MenuItems.ToList();
            _context.MenuItems.RemoveRange(allItems);
            await _context.SaveChangesAsync();
        }

    }
}
