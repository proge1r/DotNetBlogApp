using System.Collections.Generic;

namespace BlogSphere.Models.ViewModels
{
    public class UserListViewModel
    {
        public IEnumerable<User> Users { get; set; }

        public string SearchString { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}

