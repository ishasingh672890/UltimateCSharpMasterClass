// 
Console.WriteLine("Hello!");
Console.WriteLine("Input the first number:");
int int1 = int.Parse(Console.ReadLine());
Console.WriteLine("Input the second number:");
int int2 = int.Parse(Console.ReadLine());
Console.WriteLine("What do you want to do with those numbers?");
Console.WriteLine("[A]dd");
Console.WriteLine("[S]ubtract");
Console.WriteLine("[M]ultiply");
string response = Console.ReadLine().ToUpper();
int result;
if (response == "A")
{
    result = int1 + int2;
}
else if (response == "S")
{
    result = int1 - int2;
}
else if (response == "M")
{
    result = int1 * int2;
}
else
{
    result = 0;
    Console.WriteLine("Invalid Option");
}



Console.WriteLine("Result is " + result);
Console.WriteLine("Press any key to close");


