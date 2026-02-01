// aca haremos la inyeccion de dependencias

using CsBases.Fundamentals;

public class ProductManager
{
  // esta propiedad es privada y de tipo ILabelService
  private readonly ILabelService _labelService;

  // en el constructor hacemos la inyeccion de dependencias
  public ProductManager(ILabelService labelService)
  {
    _labelService = labelService;
  }

  public void PrintLabel(Product product)
  {
    var label = _labelService.GenerateLabel(product);
    WriteLine(label);
  }

}