using Lab2_DataStructures;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

class Program
{
    static void Main()
    {

        //Part 1

        Part1.GetIndex(Utilities.GenerateRandomIntArray(100000, 1, 100));

        Console.ReadLine();

        Part1.InsertFromMiddle(Utilities.GenerateRandomIntArray(100000, 1, 100), 99);

        Console.ReadLine();

        Part1.DeleteFromMiddle(Utilities.GenerateRandomIntArray(100000, 1, 100));

        Console.ReadLine();

        //Part 2

        Part2.NaiveAddToString("Connor", 10000);

        Console.ReadLine();

        Part2.StringBuilderAddToString("Connor", 10000);

        Console.ReadLine();

        Part2.CapitalizeFirstLetters("Connor, Ion, Sart, Roedl, erri, reki, dio");

        Console.ReadLine();

        //Part 3

        Part3.AddNameToEndOfList(Utilities.GenerateRandomNameList(100000), "Connor");

        Console.ReadLine();

        Part3.InsertInMiddleOfList(Utilities.GenerateRandomNameList(100000), "Connor");

        Console.ReadLine();

        Part3.RemoveFromEndOfList(Utilities.GenerateRandomNameList(100000));

        Console.ReadLine();

        Part3.RemoveFromMiddleOfList(Utilities.GenerateRandomNameList(100000));

        Console.ReadLine();

        Part3.SearchNameInList(Utilities.GenerateRandomNameList(100000), "Connor");

        Console.ReadLine();

        Part4.InsertAtBeginningListVsArray(100000);

        Console.ReadLine();

        Part4.InsertAtEndListVsArray(100000);


    }


}