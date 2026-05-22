namespace AlgoritmosED.Services;

public class SalaryCalculator: ISalaryCalculator
{
    private const int RegularHoursLimit = 40;
    private const decimal OvertimeMultiplier = 1.5m;
    private const int WeeksInMonth = 4;

    public decimal CalculateMonthlySalary(decimal weeklyHours, decimal hourlyRate)
    {
        if (weeklyHours < 0 || hourlyRate < 0)
            throw new ArgumentException("Las horas y la tarifa deben ser valores positivos.");

        decimal weeklySalary = CalculateWeeklySalary(weeklyHours, hourlyRate);
        return weeklySalary * WeeksInMonth;
    }

    private decimal CalculateWeeklySalary(decimal weeklyHours, decimal hourlyRate)
    {
        if (weeklyHours <= RegularHoursLimit)
        {
            return weeklyHours * hourlyRate;
        }

        decimal regularPay = RegularHoursLimit * hourlyRate;
        decimal overtimeHours = weeklyHours - RegularHoursLimit;
        decimal overtimePay = overtimeHours * (hourlyRate * OvertimeMultiplier);

        return regularPay + overtimePay;
    }
}