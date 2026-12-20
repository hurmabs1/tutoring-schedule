using Spectre.Console;
using TutoringSchedule.Domain;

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

            var repo = new InMemoryStudentRepository();


            while (true)
            {
                string selectedItem = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[blue]Главное меню[/]").AddChoices(actions));

                switch (selectedItem)
                {
                    case "Добавить ученика":
                        AddStudentFlow(repo);
                        Console.ReadKey(true);
                        AnsiConsole.Clear();
                        break;

                    case "Показать список учеников":
                        ShowStudentsTable(repo);
                        Student selectedStudent = ChooseStudentForInfo(repo);
                        PrintPanel(selectedStudent);
                        OperationOnStudent(selectedStudent, repo);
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

         public static void AddStudentFlow(InMemoryStudentRepository repo)
        {
            string fullName = AskFulName("ученика");
            int grade = AskGrade();
            string parentFullName = AskFulName("родителя");
            string parentPhone = AskPhone("родителя");

            bool hasphone = AnsiConsole.Confirm("Есть ли номер у ученика?", false);

            string? studentPhone = (hasphone ? AskPhone("ученика") : null);
            

            

            var student = new Student(fullName, grade, parentFullName, parentPhone, studentPhone);
            repo.Add(student);
            AnsiConsole.MarkupLine($"[green]Ученик успешно добавлен.[/]");
        }

         public static string AskFulName(string name)
        {
            return AnsiConsole.Prompt(new TextPrompt<string>($"Введите [green]ФИО {name}:[/]").Validate(input =>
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

        public static int AskGrade()
        {
            return AnsiConsole.Prompt(new TextPrompt<int>("Введите [green]класс ученика:[/]").ValidationErrorMessage("[red]Ошибка: нужно ввести целое число![/]")
               .Validate(n =>
               {
                   if (n < 1 || n > 11) return Spectre.Console.ValidationResult.Error("[red]Класс должен быть от 1 до 11[/]");

                   return Spectre.Console.ValidationResult.Success();
               }));
        }


        

        

        public static string AskPhone(string name)
        {
            return AnsiConsole.Prompt(new TextPrompt<string>($"Введите [green]номер телефона {name}:[/](например, +375 29 123-45-67):").Validate(input =>
            {
                if (string.IsNullOrWhiteSpace(input))

                    return Spectre.Console.ValidationResult.Error("[red]номер не можеть быть пустым[/]");

                if (!input.All(c => char.IsDigit(c) || char.IsWhiteSpace(c) || c is '-' or ')' or '(' or '+'))

                    return Spectre.Console.ValidationResult.Error("[red]Номер содержит недопустимые символы [/]");

                return Spectre.Console.ValidationResult.Success();
            }
           )).Trim();
        }


        public static void ShowStudentsTable(InMemoryStudentRepository repo)
        {
            var students = repo.GetAll().Where(s => s.IsActive == true).ToList();

            if (students.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Список учеников пока пуст.[/]");
                return;

            }

            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey).Title("Список учеников");

            table.AddColumn(new TableColumn("[bold green]№[/]").Centered());
            table.AddColumn(new TableColumn("[bold green]ФИО ученика[/]"));
            table.AddColumn(new TableColumn("[bold green]Класс[/]").Centered());
            table.AddColumn(new TableColumn("[bold green]ФИО родителя[/]"));
            table.AddColumn(new TableColumn("[bold green]Телефон родителя[/]").Width(20));
            table.AddColumn(new TableColumn("[bold green]Телефон ученика[/]").Width(20));

            for (int i = 0; i < students.Count; i++)
            {
                table.AddRow(
                    (i + 1).ToString(),
                    students[i].Fullname.EscapeMarkup(),
                    $"{students[i].Grade} класс",
                    students[i].ParentFullName.EscapeMarkup(),
                    students[i].ParentPhone.EscapeMarkup(),
                    string.IsNullOrEmpty(students[i].StudentPhone) ? "[bold grey]Не указан[/]" : students[i].StudentPhone.EscapeMarkup()
                    );
            }
            AnsiConsole.Write(table);

        }


        public static Student ChooseStudentForInfo(InMemoryStudentRepository repo)
        {
            var students = repo.GetAll().Where(s => s.IsActive).ToList();
            Student selectedStudent = AnsiConsole.Prompt(
            new SelectionPrompt<Student>()
            .Title("Выберите ученика для действий:")
            .UseConverter(s => s.Fullname.EscapeMarkup())
            .AddChoices(students));

            return selectedStudent;
        }
        public static void PrintPanel(Student selectedStudent)
        {
            var content = new Markup(
             $"[bold]ФИО:[/] {selectedStudent.Fullname.EscapeMarkup()}\n" +
                 $"[bold]Класс:[/] {selectedStudent.Grade} класс\n" +
                 $"[bold]ФИО родителя:[/] {selectedStudent.ParentFullName}\n" +
                 $"[bold]Номер родителя:[/] {selectedStudent.ParentPhone}\n" +
                 $"[bold]Номер ученика:[/] {(string.IsNullOrWhiteSpace(selectedStudent.StudentPhone) ? "Не указан" :  selectedStudent.StudentPhone)}"
                 );

            var panel = new Panel(content)
                .Header("[bold green] Карточка ученика [/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Green)
                .Padding(2, 1);
            AnsiConsole.Clear();
            AnsiConsole.Write(panel);
        }


        public static void OperationOnStudent(Student selectedStudent, InMemoryStudentRepository repo)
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
                    bool isConfirm = AnsiConsole.Confirm("Вы уверены, что хотите удалить этого ученика?", false);
                    if (isConfirm)
                    {
                        repo.ArchiveStudent(selectedStudent) ;
                        AnsiConsole.MarkupLine("\n[green]Студент успешно удалён[/]");

                    }
                    break;
            }
        }
    }

    
}
