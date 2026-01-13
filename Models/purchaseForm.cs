using System.ComponentModel.DataAnnotations;

namespace final_project.Models
{
    public class purchaseForm
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Contact is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Contact { get; set; }

        public string PurchaseCode { get; set; }

        [Required(ErrorMessage = "Please enter your query")]
        public string Query { get; set; }
    }
}
