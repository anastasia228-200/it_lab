namespace Tasks;

public static class Task1_GeneratePrimes
{
    public static int[] GeneratePrimes(int n)
    {
        /* TODO:
        * 1. Вернуть массив из первых n простых чисел в порядке возрастания.
        * 2. Если n <= 0, вернуть пустой массив.
        * 3. Можно реализовать любое корректное (хоть не самое оптимальное) определение простого числа.
        */

        if (n <= 0)
            return new int[0];

        int[] primes = new int[n];
        int count = 0;
        int candidate = 2; // первое простое число

        while (count < n)
        {
            if (IsPrime(candidate))
            {
                primes[count] = candidate;
                count++;
            }
            candidate++;
        }

        return primes;
    }

    private static bool IsPrime(int number)
    {
        if (number < 2)
            return false;

        if (number == 2)
            return true;

        if (number % 2 == 0)
            return false;

        // проверяем делители до квадратного корня из числа
        for (int i = 3; i * i <= number; i += 2)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }
}