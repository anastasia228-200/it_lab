namespace Tasks;

//Чтение, фильтрация и запись CSV
//CSV-файл employees.csv, где каждая строка имеет формат: Name,Department,Salary
//Пример содержимого:
//Ivan,IT,1000
//Anna,HR,1200
//Petr,IT,900
//Olga,Finance,1100

public class CsvEmployee
{
    public string Name { get; set; }
    public string Department { get; set; }
    public double Salary { get; set; }
}

public static class Task9_CsvOperations
{
    public static List<CsvEmployee> ReadEmployeesFromCsv(string pathCsv)
    {
        /* TODO:
        * - Если pathCsv == null/пустая строка — ArgumentException.
        * - Если файла нет — вернуть пустой список.
        * - Иначе считать все строки (File.ReadAllLines).
        * - Пропустить первую строку с заголовками (Name,Department,Salary).
        * - Для каждой следующей строки разбить через ',' и создать Employee
        *   (Name:string, Department:string, Salary:double).
        * - Если какая-то строка невалидна (не 3 колонки или Salary не число) — пропустить её (не бросать).
        * - Вернуть список успешно распаршенных Employee.
        */

        if (string.IsNullOrEmpty(pathCsv))
            throw new ArgumentException("Path cannot be null or empty", nameof(pathCsv));

        //если файла не существует - возвращаем пустой список
        if (!File.Exists(pathCsv))
            return new List<CsvEmployee>();

        var employees = new List<CsvEmployee>();
        string[] lines = File.ReadAllLines(pathCsv);

        //пропускаем заголовок и обрабатываем остальные строки
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            //пропускаем пустые строки
            if (string.IsNullOrEmpty(line))
                continue;

            string[] parts = line.Split(',');

            //проверяем что строка содержит ровно 3 колонки
            if (parts.Length != 3)
                continue;

            //пробуем распарсить зарплату
            if (!double.TryParse(parts[2].Trim(), out double salary))
                continue;

            //создаем сотрудника
            var employee = new CsvEmployee
            {
                Name = parts[0].Trim(),
                Department = parts[1].Trim(),
                Salary = salary
            };

            employees.Add(employee);
        }

        return employees;
    }

    public static void WriteHighSalaryToCsv(
        string inputCsvPath,
        string outputCsvPath,
        double minSalary)
    {
        /* TODO:
        * - Прочитать список из первого метода ReadEmployeesFromCsv(inputCsvPath).
        * - Использовать LINQ: отфильтровать те, у кого Salary >= minSalary.
        * - Создать новый CSV-файл по пути outputCsvPath.
        * - Записать строку-заголовок "Name,Department,Salary".
        * - Для каждого отфильтрованного Employee добавить строку "Name,Department,Salary".
        * - Если inputCsvPath == null или outputCsvPath == null/пустая строка — ArgumentException.
        */

        if (string.IsNullOrEmpty(inputCsvPath))
            throw new ArgumentException("Input path cannot be null or empty", nameof(inputCsvPath));

        if (string.IsNullOrEmpty(outputCsvPath))
            throw new ArgumentException("Output path cannot be null or empty", nameof(outputCsvPath));

        //читаем сотрудников из CSV
        var employees = ReadEmployeesFromCsv(inputCsvPath);

        //фильтруем по зарплате
        var highSalaryEmployees = employees.Where(e => e.Salary >= minSalary).ToList();

        //создаем список строк для записи
        var linesToWrite = new List<string>
        {
            "Name,Department,Salary" // Заголовок
        };

        //добавляем данные сотрудников
        foreach (var employee in highSalaryEmployees)
        {
            string line = $"{employee.Name},{employee.Department},{employee.Salary}";
            linesToWrite.Add(line);
        }

        //записываем в файл
        File.WriteAllLines(outputCsvPath, linesToWrite);
    }
}