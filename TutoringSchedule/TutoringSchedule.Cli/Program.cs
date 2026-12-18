using Spectre.Console;
using System.ComponentModel.DataAnnotations;

namespace TutoringSchedule.Cli

{
    internal class Program
    {
        static void Main(string[] args)
        {
            var actions = new string[4]
            {
                "Добавить ученика",
                "Показать список учеников",
                "Расписание на сегодня",
                "Выход"
            };


            while (true)
            {
                string selectedItem = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[blue]Главное меню[/]").AddChoices(actions));

                switch (selectedItem)
                {
                    case "Добавить ученика":
                        AddStudentFlow();
                        Console.ReadKey(true);
                        AnsiConsole.Clear();
                        break;

                    case "Показать список учеников":
                        AnsiConsole.MarkupLine($"[yellow]Функция '{selectedItem}' пока не реализована.[/]");
                        AnsiConsole.MarkupLine("\n[grey]Нажмите любую клавишу для возврата в меню...[/]");
                        Console.ReadKey(true);
                        AnsiConsole.Clear();
                        break;

                    case "Расписание на сегодня":
                        AnsiConsole.MarkupLine($"[yellow]Функция '{selectedItem}' пока не реализована.[/]");
                        AnsiConsole.MarkupLine("\n[grey]Нажмите любую клавишу для возврата в меню...[/]");
                        Console.ReadKey(true);
                        AnsiConsole.Clear();
                        break;

                    case "Выход":
                        return;
                }


            }

            void AddStudentFlow()
            {
                string fullname = AnsiConsole.Prompt(new TextPrompt<string>("Введите [green]ФИО ученика:[/]").Validate(input =>
                {
                    if (string.IsNullOrWhiteSpace(input)) 

                        return Spectre.Console.ValidationResult.Error("[red]ФИО не можеть быть пустым[/]");

                    if (!input.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-'))
                    
                        return Spectre.Console.ValidationResult.Error("[red]ФИО должно содержать только буквы[/]");

                    if(input.Trim().Length < 2)
                        return Spectre.Console.ValidationResult.Error("[red]ФИО не может быть таким коротким[/]");

                    return Spectre.Console.ValidationResult.Success();
                }
                )).Trim();

                int grade = AnsiConsole.Prompt(new TextPrompt<int>("Введите [green]класс ученика:[/]").ValidationErrorMessage("[red]Ошибка: нужно ввести целое число![/]")
                    .Validate(n =>
                    {
                        if(n < 1 || n > 11) return Spectre.Console.ValidationResult.Error("[red]Класс должен быть от 1 до 11[/]");

                        return Spectre.Console.ValidationResult.Success();
                    }));
            }
            




    }

         
    }

    
}
