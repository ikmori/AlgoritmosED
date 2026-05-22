namespace AlgoritmosED.Services;

public class NumberValidator: INumberValidator
{
    public bool IsSumOfTwoEqualToThird(decimal num1, decimal num2, decimal num3)
    {
        return (num1 + num2 == num3) || 
               (num1 + num3 == num2) || 
               (num2 + num3 == num1);
    }
}