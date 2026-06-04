//Ejercicio 1.Refactoriza el siguiente código para mejorar los nombres de variables:

using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Calculator calculadora = new Calculator();
        int total = calculadora.Sumar(10, 20); //guardamos el resultado en nuestra variablee

        calculadora.MostrarResultado(total);
    }
public class Calculator
{
    public int Sumar(int primerNumero, int segundoNumero)
    {
        int calcular = primerNumero + segundoNumero;
        return calcular;
    }

    public void MostrarResultado(int resultado)
    {
        Console.WriteLine("El resultado de la suma es: " +  resultado);
    }

    }

}





//Ejercicio 2
public class UserManager
{
    public void CrearUsuario(string nombre, int edad, string email)
    {
        if (edad < 18)
        {
            Console.WriteLine("Usuario menor de edad");
            return; //sale del metodo
        }

        if (nombre.Length == 0)
        {
            Console.WriteLine("Nombre vacío");
            return;
        }

        if (email.Length == 0)
        {
            Console.WriteLine("Email vacío");
            return;
        }
            Console.WriteLine("Usuario creado");
        
        
    }
}

/*¿Qué nombres de parámetros podrían ser mejores?
//R: Nombres identificativos.
¿Cuántos niveles de anidamiento hay? ¿Es excesivo?
R: Hay 3 niveles un if metido dentro de otro, es excesivo 
¿Cómo podrías simplificar la lógica condicional?*/
//R:Poniendo if seguidos y si algo falla con los returns que salga del metodo




/*Ejercicio 3: Refactorizar Método con Múltiples Responsabilidades
El siguiente método hace demasiadas cosas. Refactoriza para separar responsabilidades:*/

//Refactoriza el método principal para que simplemente orqueste estos métodos
public class OrderProcessor
{
    // Simulamos las herramientas que usa el método para que no den error
    private object DataBase;
    private object EmailService;

    public void ProcessOrder(Order o)
    {

        //Crea un método para validar el pedido

        if (!ValidarPedido(o)) return; // Si no es válido se corta.
        decimal total = CalcularTotal(o);
        total = AplicarDescuento(o, total);

        database.SaveOrder(o);


        EnviarEmailConfirmacion(o, total);
    }

    // Validamos el pedido 
    private bool ValidarPedido(Order o)
    {
        if (o.Items.Count == 0) return false;
        if (o.Customer == null) return false;
        return true; // si todo esta bien ha pasado la prueba 
    }
    //Crea un método para calcular el total
    private decimal CalcularTotal(Order o)
    {
        decimal total = 0;
        foreach (var item in o.Items)
        {
            total += item.Price * item.Quantity;
        }
        return total;
    }

    private decimal AplicarDescuento(Order o, decimal total)
    {
        if (o.Customer.IsVIP)
        {
            return total * 0.9m; // descuento si es VIP
        }
        return total; 
    }
}



//+Ejercicio 4: Mejorar Comentarios
//Reescribe el siguiente código eliminando comentarios innecesarios y usando nombres descriptivos:

public class CalculosMatematicos
{
    public int CalcularResultado(int numero1, int numero2)
{
    int suma = numero1+ numero2;

    int multiplicación= suma * 2;

    int resultadoFinal = multiplicación - 5;

    return resultadoFinal;
}
}
//Todos los comentarios son innecesarios ya que describe cosas obvias.






/*Ejercicio 5: Caso Real -Refactorizar Código Legacy
Refactoriza completamente este código aplicando todos los principios de Clean Code:*/

public class Usuario
{
    // Ponemos nombres descriptivos
    public int idUsuario;
    public int edad;
    public string nombre;
    public string email;

    public void AsignarDatos(int id, int edadUsuario, string nombreUsuario, string emailUsuario)
    {
        idUsuario = id;
        edad = edadUsuario;
        nombre = nombreUsuario;
        email = emailUsuario;
    }

    public void ComprobarEdad()
    {
        if (edad < 18)
        {
            Console.WriteLine("No es mayor de edad");
        }
        else
        {
            Console.WriteLine("Sí es mayor de edad");
        }
    }
    public void EnviarEmail()
    {
        if (email.Length == 0) return; 

        Console.WriteLine("Email sent to: " + email);
    }
}
//codigo con nombres indentificativo, sin necesidad de poner comentarios ya que es bastante obvio lo que hace, tambien separamos los metodos para que sean mas claros y sin anidamientos innecesarios



/*Ejercicio 6: Refactoriza este código y explica que patrón de refactoring de los vistos en clase has usado y en que consiste.*/



public class Ejercicio6Program
{
    public static void Main()
    {
        // Llamamos a los métodos que creamos abajo para limpiar el Main
        PedirYMostrarDatosUsuario();
    }

    public static void PedirYMostrarDatosUsuario()
    {
        // 1. Entrada de datos
        Console.WriteLine("Enter your name: ");
        string name = Console.ReadLine();

        Console.WriteLine("Enter your address: ");
        string address = Console.ReadLine();

        Console.WriteLine("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter your phone number: ");
        string phoneNumber = Console.ReadLine();

        // 2. Salida de datos
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Address: " + address);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Phone Number: " + phoneNumber);

        Console.ReadLine();
    }
}


//El programa principal estaba lleno  de instrucciones sueltas que pedían el nombre, la dirección, la edad y luego lo pintaban todo por pantalla,
//lo que hacía que se viera súper desordenado y agobiante de leer.
//Para solucionar esto he metido todas las lineas que se veian juntas dentro de una función nueva que la he llamado PedirYMostrarDatosUsuario, basicamente partimos y separamos 
//el codigo de manera que quede en trozos pequeños especificos con nombre identificativo para que cualquiera pueda mirarlo y entenderlo ya que tambien los comentarios
//ayudan a entender la idea, solo los comentarios necesario.