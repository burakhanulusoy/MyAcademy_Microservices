namespace ECommerce.Catalog.DTOs.ProductDtos
{
    public record UpdateProductDto(string Id,
                                   string Name,
                                   string Description,
                                   decimal Price,
                                   int Stock,
                                   string ImageUrl,
                                   string CategoryName);
    
}
