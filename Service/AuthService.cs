using BlazorCoffee.Data;
using BlazorCoffee.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorCoffee.Service
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        // Get all users
        public async Task<List<Auth>> GetAuthModelsAsync()
        {
            return await _context.AuthModels.ToListAsync();
        }

        // Add new user
        public async Task AddAuthAsync(Auth auth)
        {
            _context.AuthModels.Add(auth);
            await _context.SaveChangesAsync();
        }

        // Get user by Id
        public async Task<Auth?> GetAuthByIdAsync(int id)
        {
            return await _context.AuthModels.FindAsync(id);
        }

        // Update user
        public async Task UpdateAuthAsync(Auth existingAuth, Auth updatedAuth)
        {
            existingAuth.UserName = updatedAuth.UserName;
            existingAuth.Email = updatedAuth.Email;
            existingAuth.Password = updatedAuth.Password;

            _context.AuthModels.Update(existingAuth);
            await _context.SaveChangesAsync();
        }

        // Delete user
        public async Task DeleteAuthAsync(Auth auth)
        {
            _context.AuthModels.Remove(auth);
            await _context.SaveChangesAsync();
        }

        public async Task<Auth?> AuthenticateAsync(string email, string password)
        {
            var user = await _context.AuthModels.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;

            // For now, simple password check. Later you can hash passwords.
            return user.Password == password ? user : null;
        }
    }
}
