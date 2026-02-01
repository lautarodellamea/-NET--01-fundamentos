
namespace CsBases.Fundamentals;


// Clase con la implementacion de la interfaz
public class Product : IProduct
{
  public int Id { get; set; }

  // Decorador para convertir un string en mayusculas (lo tenemos que crear antes)
  [UpperCase]
  public string? Name { get; set; }
  public decimal Price
  {
    get; set;

  }
  public DateTime CeatedAt { get; set; }
  public Guid UniqueCode { get; set; }

  public Product(string name, decimal price)
  {
    Name = name;
    Price = price;
    CeatedAt = DateTime.Now;
    UniqueCode = Guid.NewGuid();
  }

  // metodo para aplicar un descuento
  public void ApplyDiscount(decimal percentage)
  {
    var discountAmount = Price * (percentage / 100);
    Price -= discountAmount;
  }

  // metodo para obtener la descripcion del producto
  // el virtual permite sobreescribir el metodo al hacer herencia
  public virtual string GetDescription()
  {
    return $"{Name} - {Price:C}";
  }

}


// clase que hereda de la clase Product
//  producto que dura un par de dias
class ServiceProduct : Product
{
  public int DurationInDays { get; set; }

  // Llama al constructor de la clase padre (Product) pasando name y price (equivalente a super() en javascript)
  public ServiceProduct(string name, decimal price, int durationInDays) : base(name, price)
  {
    DurationInDays = durationInDays;
  }


  // sobreescribe el metodo de la clase padre
  public override string GetDescription()
  {
    return $"{base.GetDescription()} - Duración: {DurationInDays} días";
  }
}