int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 99, 667, 35, 365, -2, -3 };

int swap;
Console.WriteLine("Before Sorting");

foreach (var no in numbers) 
{
    Console.Write(no + " ");
}

Console.WriteLine("\n start sorting proceis ");

for (int k = 0; k < numbers.Length - 1; k++)
{
    if(k==5)
        Console.WriteLine();

    for (int i = 0; i < numbers.Length -1; i++)
    {
        if (numbers[i] > numbers[i + 1])
        {
            swap = numbers[i + 1];
            numbers[i + 1] = numbers[i];
            numbers[i] = swap;
        }
    }
    Console.WriteLine("Pass No. : " + (k+1));
    foreach (var number in numbers)
        Console.Write(number + " ");
    Console.WriteLine();
        
    
}

Console.WriteLine("After Sorting ");

foreach (var number in numbers)
{
    Console.Write(number + " "); 
}

Console.ReadLine();