/*
Задание 2. СЛАУ

Разработай математический модуль, который решает СЛАУ методом Гаусса.

- Программа считывает путь до файла.
- Программа считывает расширенную матрицу системы в массив.
- Программа работает с целыми числами.
- Программа выводит найденное решение СЛАУ.
- Если СЛАУ не имеет решений, то программа выводит сообщение: «The system of linear algebraic equations has no solutions».
- Программа не завершается с ошибкой при некорректных входных данных. Она выводит: «Couldn't parse a number. Please, try again» и повторяет попытку ввода.
- Если файла не существует, то должно выводиться: «Input error. File doesn't exist».

Пример 1:
Входные данные (содержимое файла):
2 1 1 2
1 -1 0 -2
3 -1 2 2

Выходные данные:
x1 = -1
x2 = 1
x3 = 3

Пример 2:
Входные данные (содержимое файла):
fdfhjk
7 -2 -1 2
6 -4 -5 3
1 2 4 5

Выходные данные:
Couldn't parse a number. Please, try again
The system of linear algebraic equations has no solutions
*/

//* /mnt/c/Users/addict/Projects/Learning/VScode/Csharp/01_Bootcamp/02_Task/file1.txt
//* /mnt/c/Users/addict/Projects/Learning/VScode/Csharp/01_Bootcamp/02_Task/file2.txt

//? Main code
Menu();



//? Методы
void Menu()
{
    while (true)
    {
        Console.WriteLine("=== Меню ===\n");
        Console.WriteLine("'1' - считать файл");
        Console.WriteLine("'2' - выйти");
        Console.Write("Слушаю ввод: ");

        string? userInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(userInput))
        {
            Console.Clear();
            Console.WriteLine("IsNullOrWhiteSpace");
            Console.ReadKey();
            Console.Clear();
        }
        else
        {
            if (userInput == "1")
            {
                string[] file = ReadFile("Введите путь до файла: ");
                int[,] matrix = CreateMatrix(file);
                DrawMatrix(matrix);
                Console.WriteLine();
                SolveGauss(matrix);

                Console.ReadKey();
                Console.Clear();
            }
            else if (userInput == "2")
            {
                Console.WriteLine("Для выхода нажмите любую клавишу.");
                Console.ReadKey();
                Console.Clear();
                break;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("\nОшибка, введите '1' или '2'");
                Console.ReadKey();
                Console.Clear();
            }
        }

    }
}

string[] ReadFile(string message)
{
    while (true)
    {
        Console.Write(message);
        string? path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("Input error. File doesn't exist");
        }
        else
        {
            return File.ReadAllLines(path);
        }

        Console.ReadKey();
        Console.Clear();
    }
}

int[,] CreateMatrix(string[] lines)
{
    List<int[]> validRows = new List<int[]>();

    foreach (var line in lines)
    {
        string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0) { continue; }

        bool isValid = true;

        int[] rowValues = new int[tokens.Length];

        for (int i = 0; i < tokens.Length; i++)
        {
            if (int.TryParse(tokens[i], out rowValues[i]) == false)
            {
                isValid = false;
                break;
            }
        }

        if (!isValid)
        {
            Console.WriteLine("Couldn't parse a number. Please, try again");
            continue;
        }
        validRows.Add(rowValues);
    }

    if (validRows.Count == 0)
    {
        return null!;
    }
    else
    {
        int[,] matrix = new int[validRows.Count, validRows[0].Length];

        for (int i = 0; i < validRows.Count; i++)
        {
            for (int j = 0; j < validRows[i].Length; j++)
            {
                matrix[i, j] = validRows[i][j];
            }
        }

        return matrix;
    }
}

void DrawMatrix(int[,] matrix)
{
    if (matrix == null)
    {
        Console.WriteLine("[debug] matrix == null");
    }
    else
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}

void SolveGauss(int[,] matrix)
{
    int[,] temp = (int[,])matrix.Clone();

    int n = temp.GetLength(0);
    int m = temp.GetLength(1);

    for (int i = 0; i < n; i++)
    {
        int pivotRow = -1;

        for (int k = i; k < n; k++)
        {
            if (temp[k, i] != 0)
            {
                pivotRow = k;
                break;
            }
        }
        if (pivotRow == -1)
        {
            continue;
        }
        if (pivotRow != i)
        {
            for (int j = 0; j < m; j++)
            {
                int swap = temp[i, j];
                temp[i, j] = temp[pivotRow, j];
                temp[pivotRow, j] = swap;
            }
        }
        for (int r = i + 1; r < n; r++)
        {
            int multiplier = temp[r, i];

            for (int j = i; j < m; j++)
            {
                temp[r, j] = temp[r, j] * temp[i, i] - temp[i, j] * multiplier;
            }
        }
    }

    int[] x = new int[n];
    bool hasSolution = true;

    for (int i = n - 1; i >= 0; i--)
    {
        if (temp[i, i] == 0)
        {
            if (temp[i, m - 1] != 0)
            {
                hasSolution = false;
                break;
            }
        }

        int sum = 0;
        for (int j = i + 1; j < n; j++)
        {
            sum = sum + (temp[i, j] * x[j]);
        }

        x[i] = (temp[i, m - 1] - sum) / temp[i, i];
    }

    if (!hasSolution)
    {
        Console.WriteLine("The system of linear algebraic equations has no solutions");
    }
    else
    {
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"x{i + 1} = {x[i]}");
        }
    }
}