namespace Tasks;

public class Task6_MergeDictionaries
{
    public static Dictionary<TKey, TValue> MergeDictionaries<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver)
    {
        /* TODO:
        * 1. Если first, second или conflictResolver == null — бросить ArgumentNullException.
        * 2. Объединить две словаря:
        *    – Для ключей, которые есть только в одном словаре, просто взять соответствующие пары <ключ,значение>.
        *    – Если ключ есть и в first, и во second, то нужно вызвать conflictResolver(valueFromFirst, valueFromSecond) 
        *      и подставить результат в объединённый словарь.
        * 3. Вернуть итоговый Dictionary<TKey, TValue>.
        */

        if (first == null)
            throw new ArgumentNullException(nameof(first));
        if (second == null)
            throw new ArgumentNullException(nameof(second));
        if (conflictResolver == null)
            throw new ArgumentNullException(nameof(conflictResolver));

        var result = new Dictionary<TKey, TValue>();

        //добавляем все элементы из первого словаря
        foreach (var kvp in first)
        {
            result[kvp.Key] = kvp.Value;
        }

        //обрабатываем элементы из второго словаря
        foreach (var kvp in second)
        {
            if (result.ContainsKey(kvp.Key))
            {
                //если ключ уже есть - вызываем функцию разрешения конфликтов
                result[kvp.Key] = conflictResolver(result[kvp.Key], kvp.Value);
            }
            else
            {
                //если ключа нет - просто добавляем
                result[kvp.Key] = kvp.Value;
            }
        }

        return result;
    }
}