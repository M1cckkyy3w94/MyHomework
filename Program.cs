
Console.Write("Введите размер матрицы: ");
int n = int.Parse(Console.ReadLine());

int[,] matrix = new int[n, n];
Random rnd = new Random();

while (true)
{
    Console.WriteLine("\n--- МЕНЮ ---");
    Console.WriteLine("1 - Заполнить рандомными числами");
    Console.WriteLine("2 - Показать матрицу");
    Console.WriteLine("3 - Главная диагональ и сумма");
    Console.WriteLine("4 - Транспонировать матрицу");
    Console.WriteLine("5 - Поменять столбцы");
    Console.WriteLine("6 - Поменять строки");
    Console.WriteLine("0 - Выход");

    Console.Write("Ваш выбор: ");
    int choice = int.Parse(Console.ReadLine());

    if (choice == 0)
        break;

    switch (choice)
    {
        case 1:
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    matrix[i, j] = rnd.Next(-9, 10);

            Console.WriteLine("Матрица заполнена");
            break;

        case 2:
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write($"{matrix[i, j],4}");
                Console.WriteLine();
            }
            break;

        case 3:
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        sum += matrix[i, j];
                    }

                    Console.Write($"{matrix[i, j],4}");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
            Console.WriteLine($"Сумма главной диагонали: {sum}");
            break;

        case 4:
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                {
                    int temp = matrix[i, j];
                    matrix[i, j] = matrix[j, i];
                    matrix[j, i] = temp;
                }

            Console.WriteLine("Матрица транспонирована");
            break;

        case 5:
            Console.Write("Первый столбец: ");
            int c1 = int.Parse(Console.ReadLine());
            Console.Write("Второй столбец: ");
            int c2 = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                int temp = matrix[i, c1];
                matrix[i, c1] = matrix[i, c2];
                matrix[i, c2] = temp;
            }

            Console.WriteLine("Столбцы поменяны");
            break;

        case 6:
            Console.Write("Первая строка: ");
            int r1 = int.Parse(Console.ReadLine());
            Console.Write("Вторая строка: ");
            int r2 = int.Parse(Console.ReadLine());

            for (int j = 0; j < n; j++)
            {
                int temp = matrix[r1, j];
                matrix[r1, j] = matrix[r2, j];
                matrix[r2, j] = temp;
            }

            Console.WriteLine("Строки поменяны");
            break;

        default:
            Console.WriteLine("Такого выбора нету!");
            break;
    }
}
