using System;
public class Program
{
    public static void Main()
    {
        const string InRange = "number inside range = {0}";

        int minValue = 10;
        int maxValue = 50;

        int realValue = Validation();
        bool rangeValidation = false;

        if (realValue < maxValue && realValue > minValue)
        {
            rangeValidation = true;
            Console.WriteLine(InRange, rangeValidation);
        }
        else
        {
            rangeValidation = false;
            Console.WriteLine(InRange, rangeValidation);
        }

    }
    public static int Validation()
    {
        const string WelcomeMSG = "type a natural number between 10 and 50";
        const string MsgInput = "\nenter the number ";
        const string ErrorNotNatural = "that's not a natural number";
        Console.Write(WelcomeMSG);
        int value = 0;
        do
        {
            try
            {
                Console.Write(MsgInput);
                value = Convert.ToInt32(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine(ErrorNotNatural);
            }

        } while (value < 1);
        return value;
    }


}
