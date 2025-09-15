using System;
using System.Text.RegularExpressions;

class LoginValidator
{
    static void Main()
    {
        Console.Write("Введiть логiн: ");
        string login = Console.ReadLine();

        Regex regex = new Regex(@"^[A-Za-z][A-Za-z0-9]{1,9}$");

        if (regex.IsMatch(login))
        {
            Console.WriteLine("Логiн коректний");
        }
        else
        {
            Console.WriteLine("Логiн некоректний. Вiн має бути 2-10 символiв, починатись з лiтери та мiстити лише букви i цифри.");
        }
    }
}
