namespace ECommerce.Catalog.DTOs.ProductDtos
{
    public record ResultProductDto(string Id,
                                   string Name,
                                   string Description,
                                   decimal Price,
                                   int Stock,
                                   string ImageUrl,
                                   string CategoryName
                                                                       
                                  );
                                  
    
}
