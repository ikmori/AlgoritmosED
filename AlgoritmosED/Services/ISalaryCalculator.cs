namespace AlgoritmosED.Services;

public interface ISalaryCalculator
{
    decimal CalculateMonthlySalary(decimal weeklyHours, decimal hourlyRate);
}