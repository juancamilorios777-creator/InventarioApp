
using System.Reflection;
var version = Assembly.GetExecutingAssembly().GetName().Version;

String desarrollador = "Juan Camilo Rios Arcila";
String versionSO = "Windows 11";
String funcion = "el proyecto de consola que llevará el control de productos de la compañía. Antes de escribir cualquier lógica de negocio, de la empresa TechStore SAS.";
String modulos = " Usuarios, Inventario, Ventas, Compras, Reportes.";
int endpoints = 15;

Console.WriteLine($"El Nombre del desarrollador del programa es : {desarrollador}");
Console.WriteLine($"El sistema operativo es: {versionSO}");
Console.WriteLine($"La función del programa es: {funcion}");
Console.WriteLine($"La version del manifiesto es:  {version}");
Console.WriteLine($"Los módulos del programa son: {modulos}");
Console.WriteLine($"El número de endpoints es: {endpoints}");

Console.WriteLine("Ingrese su nombre: ");
string nombre = Console.ReadLine();

Console.WriteLine("Ingrese su edad: ");
int edad = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese su género: ");
string genero = Console.ReadLine();

Console.WriteLine("¿Eres solter@? (s/n): ");
string estadoCivil = Console.ReadLine();
bool esSoltero = estadoCivil.ToLower() == "s";

/* 1. La diferencia es que dotnet build solo traduce todo el código .cs a binarios (.dll o .exe) y revisa que no haya errores sin abrir la aplicación, mientras que dotnet run hace todo el paquete: primero compila en segundo plano y de una vez pone a ejecutar el programa en vivo. */
/* 2. Es completamente seguro borrarlas porque son carpetas basura y autoregenerables que solo guardan archivos temporales y ejecutables que el compilador vuelve a crear desde cero cuando le das dotnet build. Y antes de compartir el proyecto con un compañero, es obligatorio configurar el archivo .gitignore para que Git ignore automáticamente esas carpetas bin/ y obj/, evitando subir gigas innecesarios o causar conflictos en su máquina. */
