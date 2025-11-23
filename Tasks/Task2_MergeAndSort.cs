namespace Tasks;

public static class Task2_MergeAndSort
{
    public static int[] MergeAndSort(int[] a, int[] b)
    {
        /* TODO:
        * 1. Если a или b == null — бросить ArgumentNullException.
        * 2. Слить два массива в один.
        * 3. Отсортировать полученный массив по возрастанию.
        * 4. Вернуть результат.
        */

        //проверка на null
        if (a == null)
            throw new ArgumentNullException(nameof(a));
        if (b == null)
            throw new ArgumentNullException(nameof(b));

        //складываем
        int[] merged = new int[a.Length + b.Length];


        //копируем данные из массивов
        for (int i = 0; i < a.Length; i++)
        {
            merged[i] = a[i];
        }

        for (int i = 0; i < b.Length; i++)
        {
            merged[a.Length + i] = b[i];
        }

        //сортируем
        Array.Sort(merged);

        return merged;
    }
}