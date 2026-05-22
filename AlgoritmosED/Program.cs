using AlgoritmosED.Services;

namespace  AlgoritmosED;
public class Program
{
    public static void Main(string[] args)
    {
        ISalaryCalculator salaryCalculator = new SalaryCalculator();
        INumberValidator numberValidator = new NumberValidator();

        RunProblem1(salaryCalculator);
            
        Console.WriteLine("\n-----------------------------------\n");
            
        RunProblem2(numberValidator);
            
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
    private static void RunProblem1(ISalaryCalculator calculator)
    {
        Console.WriteLine("=== Problema 1: Cálculo de Salario Mensual ===");
            
        Console.Write("Ingrese las horas trabajadas semanalmente: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal hours))
        {
            Console.WriteLine("Entrada inválida para las horas.");
            return;
        }

        Console.Write("Ingrese la tarifa por hora: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal rate))
        {
            Console.WriteLine("Entrada inválida para la tarifa.");
            return;
        }

        try
        {
            decimal monthlySalary = calculator.CalculateMonthlySalary(hours, rate);
            Console.WriteLine($"El salario mensual final es: {monthlySalary:C2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void RunProblem2(INumberValidator validator)
    {
        Console.WriteLine("=== Problema 2: Comprobación de Suma ===");
            
        Console.Write("Ingrese el primer número: ");
        decimal num1 = decimal.Parse(Console.ReadLine() ?? "0");
            
        Console.Write("Ingrese el segundo número: ");
        decimal num2 = decimal.Parse(Console.ReadLine() ?? "0");
            
        Console.Write("Ingrese el tercer número: ");
        decimal num3 = decimal.Parse(Console.ReadLine() ?? "0");

        bool result = validator.IsSumOfTwoEqualToThird(num1, num2, num3);
            
        if (result)
        {
            Console.WriteLine("Resultado: Iguales");
        }
        else
        {
            Console.WriteLine("Resultado: Distintas");
        }
    }
}