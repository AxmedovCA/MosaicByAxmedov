using System.ComponentModel.DataAnnotations;

namespace MosaicByAxmedov.ViewModels.EmployeeViewModel
{
    public class EmployeeCreateVM
    {
        [Required]
        [MaxLength(256)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MinLength(5)]
        [MaxLength(1024)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string PositionId { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
    }
}
