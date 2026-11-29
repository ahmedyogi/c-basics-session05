using System;
using System.Text;
using ConsoleApp1;



internal class Program
{
    static void Main(string[] args)
    {
        // task1
        Book b1 = new Book();
        // Console.WriteLine(b1.password);
        //  //it gives an error because the property is private 

        // task 2
        Console.WriteLine(b1.copiesInStock); //it will compile because it's internal so the program.cs can access it

        // task 3
        b1.Title = "Title";
        Console.WriteLine(b1.Title);

        // task 4
        b1.genre = Genre.Science;
        Console.WriteLine(b1.genre);

        // task 5
        int Fiction = (int) Genre.Fiction;
        int NonFiction = (int) Genre.NonFiction;
        int Science = (int) Genre.Science;
        Console.WriteLine(Fiction);
        Console.WriteLine(NonFiction);
        Console.WriteLine(Science);

        // task 6
        int genreNumber = 1;
        Genre genre = (Genre) genreNumber;
        Console.WriteLine(genre);

        // task 7
        string s = genre.ToString();
        Console.WriteLine(s);

        // task 8
        string genreText = "Science";
        Genre genreValue = (Genre) Enum.Parse(typeof(Genre), genreText);

        // task 9
        string genreText1 = "Mystery";
    bool IsParsed = Enum.TryParse(genreText1, out Genre result);
    if(!IsParsed)
    Console.WriteLine("unknow genre");




    }
}