using Spectre.Console;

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
                        AnsiConsole.MarkupLine($"[yellow]Функция '{selectedItem}' пока не реализована.[/]");
                        AnsiConsole.MarkupLine("\n[grey]Нажмите любую клавишу для возврата в меню...[/]");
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
        }
    }
}
