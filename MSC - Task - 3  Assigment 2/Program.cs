
//Assigment 2 :: Menu Selection 

Console.WriteLine(" Please Choose an Operation ");

var Operation = double.Parse(Console.ReadLine());

switch (Operation)
{
    case 1:
        Console.WriteLine("Enter the Number 1");
        var Number_1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the Number 2");
        var Number_2 = double.Parse(Console.ReadLine());

        var sum = (Number_1 + Number_2);
        Console.WriteLine(" After Adding The Numberes " + sum);
        break;

    case 2:
        Console.WriteLine("Enter the Number 1");
        var Number_3 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the Number 2 ");
        var Number_4 = double.Parse(Console.ReadLine());

        var subt = (Number_3 - Number_4);
        Console.WriteLine(" After Subtract The Numberes " + subt);
        break;

    case 3:

        Console.WriteLine("Enter the Number 1");
        var Number_5 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the Number 2");
        var Number_6 = double.Parse(Console.ReadLine());

        var Multiply = (Number_5 * Number_6);
        Console.WriteLine(" After Multiply The Numberes " + Multiply);
        break;

    case 4:
        Console.WriteLine("Enter the Number 1");
        var Number_7 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the Number 2");
        var Number_8 = double.Parse(Console.ReadLine());

        var divide = (Number_7 / Number_8);
        Console.WriteLine(" After Multiply The Numberes " + divide);
        break;



}


