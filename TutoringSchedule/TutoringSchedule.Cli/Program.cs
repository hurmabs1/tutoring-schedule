using Spectre.Console;
using System.ComponentModel.DataAnnotations;

namespace TutoringSchedule.Cli

{
    internal class Program
    {
        public record Student(string Fullname, int Grade);
        

        
        static void Main(string[] args)
        {
            var actions = new string[4]
            {
                "Добавить ученика",
                "Показать список учеников",
                "Расписание на сегодня",
                "Выход"
            };
            var students = new List<Student>();
            var studentsNames = new List<string>();
           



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
                        ShowStudentsTable();
                        Student selectedStudent = ChooseStudentForInfo();
                        PrintPanel(selectedStudent);
                        OperationOnStudent(selectedStudent);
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
                string fullName = AskFulName();
                int grade = AskGrade();
                var student = new Student(fullName, grade);
                students.Add(student);
                AnsiConsole.MarkupLine($"[green]Ученик успешно добавлен.[/]");
               


            }
            
            string AskFulName()
            {
                return AnsiConsole.Prompt(new TextPrompt<string>("Введите [green]ФИО ученика:[/]").Validate(input =>
                {
                    if (string.IsNullOrWhiteSpace(input))

                        return Spectre.Console.ValidationResult.Error("[red]ФИО не можеть быть пустым[/]");

                    if (!input.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-'))

                        return Spectre.Console.ValidationResult.Error("[red]ФИО должно содержать только буквы[/]");

                    if (input.Trim().Length < 2)
                        return Spectre.Console.ValidationResult.Error("[red]ФИО не может быть таким коротким[/]");

                    return Spectre.Console.ValidationResult.Success();
                }
               )).Trim();
            }

            int AskGrade()
            {
                return AnsiConsole.Prompt(new TextPrompt<int>("Введите [green]класс ученика:[/]").ValidationErrorMessage("[red]Ошибка: нужно ввести целое число![/]")
                   .Validate(n =>
                   {
                       if (n < 1 || n > 11) return Spectre.Console.ValidationResult.Error("[red]Класс должен быть от 1 до 11[/]");

                       return Spectre.Console.ValidationResult.Success();
                   }));
            }

            void ShowStudentsTable()
            {
                if(students.Count == 0) 
                {
                    AnsiConsole.MarkupLine("[yellow]Список учеников пока пуст.[/]");
                    return;
                        
                }

                var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey).Title("Список учеников");

                table.AddColumn(new TableColumn("[bold green]№[/]").Centered());
                table.AddColumn(new TableColumn("[bold green]ФИО ученика[/]"));
                table.AddColumn(new TableColumn("[bold green]Класс[/]").Centered());

                for(int i = 0; i < students.Count; i++)
                {
                    table.AddRow(
                        (i + 1).ToString(),
                        students[i].Fullname.EscapeMarkup(),
                        $"{students[i].Grade} класс"
                        );
                }
                AnsiConsole.Write(table);
                
            }

            void GetListOfNames()
            {
                for (int i = 0; i < students.Count; i++)
                {
                    studentsNames.Add(students[i].Fullname);
                }
            }
            Student? ChooseStudentForInfo()
            {
                Student selectedStudent = AnsiConsole.Prompt(
                new SelectionPrompt<Student>()
                .Title("Выберите ученика для действий:")
                .UseConverter(s => s.Fullname.EscapeMarkup())
                .AddChoices(students));

                return selectedStudent;
}
            void PrintPanel(Student selectedStudent) 
            {
                var content = new Markup(
                 $"[bold]ФИО:[/] {selectedStudent.Fullname.EscapeMarkup()}\n" +
                     $"[bold]Класс:[/] {selectedStudent.Grade} класс");

                var panel = new Panel(content)
                    .Header("[bold green] Карточка ученика [/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Green)
                    .Padding(2, 1);
                AnsiConsole.Clear();
                AnsiConsole.Write(panel);
            }
            

            void OperationOnStudent(Student selectedStudent)
            {
                string selectedOperation = AnsiConsole.Prompt(
               new SelectionPrompt<string>()
               .Title("Выберите Операцию:")
               .AddChoices("Редактировать", "Удалить"));

                switch (selectedOperation)

                {
                    case "Редактировать":
                        AnsiConsole.MarkupLine($"[yellow]Функция '{selectedOperation}' пока не реализована.[/]");
                        AnsiConsole.MarkupLine("\n[grey]Нажмите любую клавишу для возврата в меню...[/]");
                        Console.ReadKey(true);
                        AnsiConsole.Clear();
                        break;

                    case "Удалить":
                        bool isConfirm = AnsiConsole.Confirm("Вы уверены, что хотите удалить этого ученика?",false);
                        if (isConfirm)
                        {
                            students.Remove(selectedStudent);
                            AnsiConsole.MarkupLine("\n[green]Студент успешно удалён[/]");

                        }
                        break;
                }
            }

        }

         
    }

    
}
