using Masenduch_Andriy;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Калькулятор Masenduch_Andriy");
Console.WriteLine($"7 + 3 = {Calculator.Add(7, 3)}");
Console.WriteLine($"7 - 3 = {Calculator.Subtract(7, 3)}");
Console.WriteLine($"7 * 3 = {Calculator.Multiply(7, 3)}");
Console.WriteLine($"7 / 3 = {Calculator.Divide(7, 3):F2}");