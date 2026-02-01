
using CsBases.Fundamentals;

class Program
{
  static async Task Main(string[] args)
  {
    WriteLine("Hello, World!");



    // Usando Product
    var laptop = new Product("Laptop", 1000);
    WriteLine(laptop.GetDescription());

    var soporte = new ServiceProduct("Soporte Técnico", 300, 30);
    WriteLine(soporte.GetDescription());

    // usando adapter
    var product = new Product("mouse", 300);
    var productDto = ProductAdapter.ToDto(product);
    WriteLine($"{productDto.Name} - {productDto.Price:C} - {productDto.Code}");


    // usando inyeccion de dependencias
    ILabelService labelService = new LabelService();
    var manager = new ProductManager(labelService);

    // cramos el producto
    var monitor = new Product("Monitor", 500);
    var installation = new ServiceProduct("Instalación de monitor", 20, 30);

    // ahora podemos imprimir el label
    manager.PrintLabel(monitor);
    manager.PrintLabel(installation);


    // usando metodos asincronos - AGREGAR ( async Task ) a la firma del metodo
    var firstProduct = await new ProductRepository().GetProduct(1);
    WriteLine($"{firstProduct.Name} - {firstProduct.Price:C}");


    // viendo decorador en funcionamiento
    // esto en .NET no va hacer falta lo hara el compilador
    AttributeProcessor.ApplyUpperCase(firstProduct);
    WriteLine($"{firstProduct.Name} - {firstProduct.Price:C}");
  }



}