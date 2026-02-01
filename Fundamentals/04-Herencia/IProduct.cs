// la interfaz es el contrato que tendra que cumplir una clase por ejemplo, aca van las propiedades y metodos que va a tener
namespace CsBases.Fundamentals;

public interface IProduct
{
  void ApplyDiscount(decimal percentage);
  string GetDescription();
}
