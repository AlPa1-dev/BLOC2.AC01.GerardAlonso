using System;
public class Program
{
    public static void Main()
    {
        const string WelcomeMSG = "type a decimal temperature in celsius or fahrenheit";
        const string TypedMSG = "the typed number is: {0}";
        const string ConvertMSG = "choose a convert method, you have 3 options";
        const string CelToFahr = "you converted {0}ºC to {1}ºF";
        const string FahrToCel = "you converted {0}ºF to {1}ºC";
        const string CelToKel = "you converted {0}ºC to {1}ºK";
        string[] ConvertOptions = { "1: Celsius to Fahrenheit", "2: Fahrenheit to Celsius", "3: Celsius to Kelvin" };
        Console.WriteLine(WelcomeMSG+"\n");
        float temperatureInput = ValidationTemperature();
        Console.WriteLine(TypedMSG,temperatureInput);
        Console.WriteLine(ConvertMSG + "\n");
        int choosenOption = OptionValidation();
        float saveInput = 0f;
        float RoundedInput = 0f;
        if (choosenOption == 1)
        {
            saveInput = temperatureInput;
            temperatureInput = (temperatureInput * 1.8f) + 32f;
            RoundedInput = (float)Math.Round(temperatureInput, 2);
            Console.WriteLine(CelToFahr,saveInput,temperatureInput);
        }
        else if (choosenOption == 2)
        {
            saveInput = temperatureInput;
            temperatureInput = (temperatureInput - 32f) * 0.5556f;
            RoundedInput = (float)Math.Round(temperatureInput, 2);
            Console.WriteLine(FahrToCel, saveInput, temperatureInput);
        }
        else
        {
            saveInput = temperatureInput;
            temperatureInput = temperatureInput + 273.15f;
            RoundedInput = (float)Math.Round(temperatureInput, 2);
            Console.WriteLine(CelToKel, saveInput, temperatureInput);
        }

    }
    public static float ValidationTemperature()
    {
        const string InputMSG = "type a number, the minimum value is -459.67 (lowest temperature on fahrenheit) ande the maximum value is 134.1 (highest temperature on fahrenheit ever registed) ";
        const string ErrorPossible = "this is not a possible temperature";

        bool validated = false;
        float RealInput = 200;
        do
        {
            try
            {
                Console.WriteLine(InputMSG);
                RealInput=float.Parse(Console.ReadLine()!);
                validated = true;
                if (RealInput < -459.67 || RealInput > 134.1)
                {
                    Console.WriteLine(ErrorPossible);
                    validated = false;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("you need to type a decimal number");
                validated = false;
            }
            
        } while (!validated);
        return RealInput;
    }
    public static int OptionValidation()
    {
        int realchoosenOption = -1;
        bool chooseValidated = false;
        do
        {
            const string OptionMSG = "type the option you want";
            string[] ConvertOptions = { "1: Celsius to Fahrenheit", "2: Fahrenheit to Celsius", "3: Celsius to Kelvin" };
            try
            {
                Console.WriteLine("\n"+OptionMSG + "\n");
                for (int i = 0; i < ConvertOptions.Length; i++)
                {
                    Console.WriteLine(ConvertOptions[i]);
                }
                realchoosenOption = Convert.ToInt32(Console.ReadLine());
                chooseValidated = true;
                if (realchoosenOption < 1 || realchoosenOption > 3)
            {
                Console.WriteLine("Out of Range");
                chooseValidated = false;
            }
            }
            catch (FormatException)
            {
                Console.WriteLine("you need to type a number");
                chooseValidated = false;
            }
            chooseValidated = true;
        } while (!chooseValidated);
        return realchoosenOption;
    }
}
