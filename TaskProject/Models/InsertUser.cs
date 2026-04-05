using Microsoft.AspNetCore.Mvc.Rendering;

namespace TaskProject.Models
{ 
        public class UserViewModel
        {
            public int UserId { get; set; }
            public string UserName { get; set; }
            public string Country { get; set; }
            public string State { get; set; }
            public string District { get; set; }
        }
    public class UserFormModel
    {   public int UserId { get; set; }
        public string UserName { get; set; }

        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }

        public List<SelectListItem> Countries { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> States { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Districts { get; set; } = new List<SelectListItem>();
        public bool IsEdit { get; set; }
    }
}
