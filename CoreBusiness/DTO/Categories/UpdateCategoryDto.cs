using System.ComponentModel.DataAnnotations;

namespace CoreBusiness.DTO.Categories;

public class UpdateCategoryDto : CategoryBaseDto
{
    public int CategoryId { get; set; }
}
