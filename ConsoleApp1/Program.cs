//mohadese kamrani
//yek barname benevisid ke se adad az karbar begirad va adad bozorgtar ra namayesh dahad
Console.Clear();
Console.ForegroundColor = ConsoleColor.Red;
Console.BackgroundColor = ConsoleColor.White;
Console.Write("Number1: ");
var number1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Number2: ");
var number2 = Convert.ToInt32(Console.ReadLine());
Console.Write("Number3: ");
var number3 = Convert.ToInt32(Console.ReadLine());
if (number1 >= number2 && number1 >= number3)
{
    Console.WriteLine("Number1");
}
if (number2 > number1 && number2 >= number3)
{
    Console.WriteLine("Number2");
}
if (number3 > number1 && number3 > number2)
{
    Console.WriteLine("Number3");
}
