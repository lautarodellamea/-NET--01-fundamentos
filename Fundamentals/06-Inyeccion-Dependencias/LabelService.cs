using CsBases.Fundamentals;

public class LabelService : ILabelService
{
  public string GenerateLabel(Product product)
  {
    return $"{product.Name} - {product.Price:C} - Código: {product.UniqueCode}";
  }
}