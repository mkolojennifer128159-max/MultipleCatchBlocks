try
{
    int num = int.Parse("abc"); // FormatException
}
catch (FormatException)
{
    Console.WriteLine("Invalid number format.");
}
catch (OverflowException)
{
    Console.WriteLine("Number too large.");
}
catch (Exception)
{
    Console.WriteLine("General error.");
}
