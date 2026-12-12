using ModShop.Data;
using ModShop.Entities;
using ModShop.IServices;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace ModShop.Services
{
    public class UserService(ModShopDbContext context) : IUserService
    {
        public void CompleteRegistration(Guid id, string firstName, string lastName, string email)
        {
            var user = context.Users.Where(u => u.Id == id).FirstOrDefault();
            user?.CompleteRegistration(firstName, lastName, email);
            context.SaveChanges();
        }

        public Guid Create(string userName, string firstName, string lastName, string email, string phoneNumber, string password)
        {
            var user = User.Create(userName, firstName, lastName, email, phoneNumber, password);
            context.Users.Add(user);
            context.SaveChanges();
            return user.Id;
        }

        public void Delete(Guid id)
        {
            var user = context.Users.Where(u => u.Id == id).FirstOrDefault();
            
            if (user != null)
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }

        public User? Get(Guid id)
        {
            return context.Users.Where(u => u.Id == id).FirstOrDefault();
        }

        public List<User> GetAll()
        {
            return context.Users.ToList();
        }

        public void Update(Guid id, string userName, string firstName, string lastName, string email, string phoneNumber, string password)
        {
            var user = context.Users.Where(u => u.Id == id).FirstOrDefault();
            if (user != null)
            {
                user.Update(userName, firstName, lastName, email, phoneNumber, password);
                context.SaveChanges();
            }
        }
        public List<Product>? GetWishlist(Guid userId)
        {
            var user = context.Users
                .Include(u => u.Wishlist)
                .FirstOrDefault(u => u.Id == userId);
            return user?.Wishlist.ToList();
        }
        public bool AddToWishlist(Guid userId, Guid productId)
        {
            var user = context.Users
                .Include(u => u.Wishlist)
                .FirstOrDefault(u => u.Id == userId);
            var product = context.Products
                .FirstOrDefault(p => p.Id == productId);

            if (user == null || product == null)
                return false;

            if (user.Wishlist.Any(p => p.Id == productId))
                return true;

            user.Wishlist.Add(product);
            context.SaveChanges();
            return true;
        }

        public bool RemoveFromWishlist(Guid userId, Guid productId)
        {
            var user = context.Users
                .Include(u => u.Wishlist)
                .FirstOrDefault(u => u.Id == userId);
            var product = context.Products
                .FirstOrDefault(p => p.Id == productId);
            if (user == null || product == null)
                return false;
            user.Wishlist.Remove(product);
            context.SaveChanges();
            return true;
        }
    }
}
