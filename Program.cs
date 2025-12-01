using System;
using System.Text;
public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        const string WelcomeMSG = "This is a price calculator for parkings";
        const string InputMSG = "How much time will you stay at the parking?";
        const string ErrorMSG = "must be a integer or decimal number";
        const string ToPay = "you will pay {0}€";
        float time = 0;

        Console.WriteLine(WelcomeMSG);
        Console.WriteLine(InputMSG);
        bool timeValidation =false;
        do
        {
            try
            {
                time = float.Parse(Console.ReadLine()!);
                timeValidation = true;
            }
            catch (FormatException)
            {
                Console.WriteLine(ErrorMSG);
                timeValidation = false;
            }
        } while (!timeValidation);
        time = (float)Math.Round(time);
        float realPrice = priceCalculator(time);
        Console.WriteLine(ToPay, realPrice);
    }
    public static float priceCalculator(float time)
    {
        const string RoundedTime = "Rounded, you will stay {0} hours";

        float toPay;
        float[] cost = { 3.50f, 2f, 1.50f };
        float payedPrice;
        Console.WriteLine(RoundedTime,time);
        if (time <= 1)
        {
            toPay = cost[0];
            payedPrice = time * toPay;
        }
        else if (time > 1 && time <= 5)
        {
            toPay = cost[1];
            payedPrice = time*toPay;
        }
        else 
        {
            toPay = cost[2];
            payedPrice = time * toPay;
        }
        return payedPrice;
    }
}
