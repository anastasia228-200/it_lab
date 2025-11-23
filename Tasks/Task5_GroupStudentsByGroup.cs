namespace Tasks;

public class Student
{
    public string Name { get; set; }
    public string Group { get; set; }
    public double GPA { get; set; }
}

public static class Task5_GroupStudentsByGroup
{
    public static Dictionary<string, List<Student>> GroupStudentsByGroup(List<Student> students)
    {
        /* TODO:
        * 1. Если students == null — бросить ArgumentNullException.
        * 2. Отфильтровать студентов с GPA < 4.0 (они не допускаются).
        * 3. Сгруппировать оставшихся по полю Group (LINQ GroupBy).
        * 4. В результате — словарь, где ключ — название группы, значение — список студентов из этой группы,
        *    отсортированных по убыванию GPA (т. е. сначала «хорошие»).
        * 5. Если после фильтрации список пуст — вернуть пустой словарь.
        */

        if (students == null)
            throw new ArgumentNullException(nameof(students));

        //фильтруем студентов с GPA >= 4.0, группируем по группе и сортируем по убыванию GPA
        var result = students
            .Where(student => student.GPA >= 4.0)
            .GroupBy(student => student.Group)
            .ToDictionary(
                group => group.Key,
                group => group.OrderByDescending(student => student.GPA).ToList()
            );

        return result;
    }
}