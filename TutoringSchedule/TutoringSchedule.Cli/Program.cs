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

            var studRepo = new InMemoryStudentRepository();
            var scheduleRepo = new InMemoryScheduleRepository();


            while (true)
            {
                string selectedItem = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[blue]Главное меню[/]").AddChoices(actions));

                switch (selectedItem)
                {
                    case "Добавить ученика":
                        AddStudentFlow(studRepo);

                        break;

                    case "Показать список учеников":
                        ShowStudentsTable(studRepo);
                        Student selectedStudent = ChooseStudentForInfo(studRepo);
                        PrintPanel(selectedStudent);
                        OperationOnStudent(selectedStudent, studRepo, scheduleRepo);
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
         public static void AddStudentFlow(InMemoryStudentRepository studRepo)
        {
            string fullName = AskFulName("ученика");
            int grade = AskGrade();
            string parentFullName = AskFulName("родителя");
            string parentPhone = AskPhone("родителя");

            bool hasphone = AnsiConsole.Confirm("Есть ли номер у ученика?", false);

            string? studentPhone = (hasphone ? AskPhone("ученика") : null);
            

            

            var student = new Student(fullName, grade, parentFullName, parentPhone, studentPhone);
            studRepo.Add(student);
            AnsiConsole.MarkupLine($"[green]Ученик успешно добавлен.[/]");
            AnsiConsole.Clear();
        }
            public static void AddScheduleFlow(InMemoryScheduleRepository ScheduleRepo, Student student)
        {
            DayOfWeek dayOfWeek = AskDayOfWeek();
            SubjectType subjectType = AskSubjectType();
            TimeSpan time = AskStartTime();



             var scheduleTemplate = new ScheduleTemplate(student.Id, dayOfWeek, time, subjectType);
            ScheduleRepo.Add(scheduleTemplate);
            AnsiConsole.MarkupLine($"[green]Шаблон занятия успешно добавлен.[/]");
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
         public static DayOfWeek AskDayOfWeek()
         {
             var daysOrder = new[]
             {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday
             };

                 return AnsiConsole.Prompt(
                     new SelectionPrompt<DayOfWeek>()
                    .Title("Выберите [green]день недели[/]:")
                    .PageSize(7)
                    .UseConverter(day => day switch
                    {
                        DayOfWeek.Monday => "Понедельник",
                        DayOfWeek.Tuesday => "Вторник",
                        DayOfWeek.Wednesday => "Среда",
                        DayOfWeek.Thursday => "Четверг",
                        DayOfWeek.Friday => "Пятница",
                        DayOfWeek.Saturday => "Суббота",
                        DayOfWeek.Sunday => "Воскресенье",
                         _ => day.ToString()
                        })
                        .AddChoices(daysOrder));
    }
        public static SubjectType AskSubjectType()
        {
            var subjectsOrder = new[]
            {
            SubjectType.Algebra,
            SubjectType.Geometry,
            SubjectType.Mixed,
            SubjectType.Other,
            
             };

            return AnsiConsole.Prompt(
                new SelectionPrompt<SubjectType>()
               .Title("Выберите [green]предмет[/]:")
               .PageSize(7)
               .UseConverter(day => day switch
               {
                   SubjectType.Algebra => "Алгебра",
                   SubjectType.Geometry => "Геометрия",
                   SubjectType.Mixed => "Смешанный",
                   SubjectType.Other => "Другое",
                   _ => day.ToString()
               })
                   .AddChoices(subjectsOrder));
        }
        public static TimeSpan AskStartTime()
        {
            return AnsiConsole.Prompt(
                new TextPrompt<TimeSpan>("Введите [green]время начала занятия[/] (в формате ЧЧ:ММ, например 16:30):")
                    .PromptStyle("yellow")
                    .ValidationErrorMessage("[red]Неверный формат! Введите время в формате ЧЧ:ММ (например, 16:30)[/]")
                    .Validate(time =>
                    {
                        if (time < TimeSpan.Zero || time >= TimeSpan.FromHours(24))
                            return Spectre.Console.ValidationResult.Error("[red]Время должно быть в пределах от 00:00 до 23:59[/]");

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
         public static void ShowStudentsTable(InMemoryStudentRepository studRepo)
        {
            var students = studRepo.GetAll().Where(s => s.IsActive == true).ToList();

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
         public static void ShowScheduleTableForStudent(InMemoryScheduleRepository scheduleRepo, Student student)
        {
            var studentSchdule = scheduleRepo.GetByStudentId(student.Id).ToList();

            if (studentSchdule.Count() == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Список шаблонов пока пуст.[/]");
                return;

            }

            var tableOfSchedule = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey).Title($"Список занятий {student.Fullname} ");

            tableOfSchedule.AddColumn(new TableColumn("[bold green]№[/]").Centered());
            tableOfSchedule.AddColumn(new TableColumn("[bold green]День[/]").Centered());
            tableOfSchedule.AddColumn(new TableColumn("[bold green]Время[/]"));
            tableOfSchedule.AddColumn(new TableColumn("[bold green]Предмет[/]").Width(20));

            for (int i = 0; i < studentSchdule.Count(); i++)
            {
                tableOfSchedule.AddRow(
                    (i + 1).ToString(),
                    GetDayName(studentSchdule[i].DayOfWeek),
                    studentSchdule[i].StartTime.ToString(@"hh\:mm"),
                    GetSubjectName(studentSchdule[i].Subject)
                    );
            }
            AnsiConsole.Write(tableOfSchedule);
        }
         public static Student ChooseStudentForInfo(InMemoryStudentRepository studRepo)
        {
            var students = studRepo.GetAll().Where(s => s.IsActive).ToList();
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
        public static void OperationOnStudent(Student selectedStudent, InMemoryStudentRepository studRepo, InMemoryScheduleRepository scheduleRepo)
        {
            string selectedOperation = AnsiConsole.Prompt(
           new SelectionPrompt<string>()
           .Title("Выберите Операцию:")
           .AddChoices("Добавить шаблон занятия", "Посмотреть шаблоны", "Редактировать", "Удалить"));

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
                        studRepo.ArchiveStudent(selectedStudent) ;
                        AnsiConsole.MarkupLine("\n[green]Студент успешно удалён[/]");

                    }
                    break;

                case "Добавить шаблон занятия":
                    AddScheduleFlow(scheduleRepo, selectedStudent);
                    Console.ReadKey(true);
                    AnsiConsole.Clear();
                    break;

                case "Посмотреть шаблоны":
                    ShowScheduleTableForStudent(scheduleRepo, selectedStudent);
                    Console.ReadKey(true);
                    AnsiConsole.Clear();
                    break;
            }
        }

        public static string GetDayName(DayOfWeek day) => day switch
        {
            DayOfWeek.Monday => "Понедельник",
            DayOfWeek.Tuesday => "Вторник",
            DayOfWeek.Wednesday => "Среда",
            DayOfWeek.Thursday => "Четверг",
            DayOfWeek.Friday => "Пятница",
            DayOfWeek.Saturday => "Суббота",
            DayOfWeek.Sunday => "Воскресенье",
            _ => day.ToString()
        };

        public static string GetSubjectName(SubjectType subject) => subject switch
        {
            SubjectType.Algebra => "Алгебра",
            SubjectType.Geometry => "Геометрия",
            SubjectType.Mixed => "Смешанный",
            SubjectType.Other => "Другое",
            _ => subject.ToString()
        };

    }


}
