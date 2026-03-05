using Microsoft.AspNetCore.Mvc;
using BlogSphere.Models;
using BlogSphere.Models.ViewModels;
using System.Linq;
using System;

namespace BlogSphere.Controllers
{
    public class UsersController : Controller
    {
        private static List<User> _allUsers = Enumerable.Range(1, 10).Select(i => new User
        {
            Id = i,
            UserName = $"Blogger_{i}",
            Email = $"user{i}@blogsphere.com",
            Role = i % 2 == 0 ? "Author" : "Reader"
        }).ToList();

        public IActionResult Index(string searchString, int pageNumber = 1)
        {
            int pageSize = 3;
            var query = _allUsers.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(u => u.UserName.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                                      || u.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var items = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new UserListViewModel
            {
                Users = items,
                SearchString = searchString,
                PageNumber = pageNumber,
                TotalPages = totalPages
            };

            return View(model);
        }
    }
}


