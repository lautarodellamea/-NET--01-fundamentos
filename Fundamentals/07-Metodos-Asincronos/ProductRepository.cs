using CsBases.Fundamentals;

public class ProductRepository
{


  // Task representa una operación asincrónica.
  // Permite ejecutar código que puede tardar (ej: llamadas a BD, APIs, archivos)
  // sin bloquear el hilo principal.
  // Con async/await esperamos el resultado de forma no bloqueante,
  // haciendo que la app siga respondiendo mientras se completa la operación.
  public async Task<Product> GetProduct(int id)
  {

    // Obtener de una base de datos, 
    // una llamada a una API externa
    // o podria ser de un arhivo
    WriteLine("Buscando producto...");
    await Task.Delay(2000);
    return new Product("Producto simulado", 500);
  }
}