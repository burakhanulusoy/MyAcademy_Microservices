namespace ECommerce.Catalog.DTOs.ProductDtos
{
  
    
    public record CreateProductDto(
                                   string Name,
                                   string Description,
                                   decimal Price,
                                   int Stock,
                                   string ImageUrl,
                                   string CategoryName);
    





}
