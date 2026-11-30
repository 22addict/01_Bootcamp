// =====================================================================
//? Задание 1. Нахождение площади выпуклого четырехугольника
//
// Разработай математический модуль, который находит площадь выпуклого
// четырехугольника как сумму площадей двух треугольников, образующих
// четырехугольник.
//
// - Программа считывает координаты вершин четырехугольника.
// - Программа работает с вещественными числами.
// - Программа вычисляет и выводит площадь четырехугольника.
// - Программа не завершается с ошибкой при некорректных входных данных. Она
//   выводит: «Couldn't parse a number. Please, try again» и повторяет попытку ввода.
// - Используй только простые типы.
//   (Подсказка: используй формулу Герона.)
//
// Входные данные | Выходные данные
// ---------------------------------------------------------------------
// hfjkj
// -1.0
// -1.0
// 1.0
// 4.0
// 3.0            | Couldn't parse a number. Please, try again Square = 10
// 0.0
// 1.0
// -1.0
// ---------------------------------------------------------------------
// -4.0
// -3.0
// -2.0
// 6.0
// 5.0            | Square = 67.5
// 3.0
// 7.0
// -3.0
// =====================================================================

//* init variables
double xA = ReadNumber("Введите значение xA:");
double yA = ReadNumber("Введите значение yA:");

double xB = ReadNumber("Введите значение xB:");
double yB = ReadNumber("Введите значение yB:");

double xC = ReadNumber("Введите значение xC:");
double yC = ReadNumber("Введите значение yC:");

double xD = ReadNumber("Введите значение xD:");
double yD = ReadNumber("Введите значение yD:");

//* sides of figure
double sideAB = SideOfFigure(xA, yA, xB, yB);
double sideBC = SideOfFigure(xB, yB, xC, yC);
double sideCD = SideOfFigure(xC, yC, xD, yD);
double sideDA = SideOfFigure(xA, yA, xD, yD);

//* diagonal of figure
double diagonalOfFogure = SideOfFigure(xA, yA, xC, yC);

//* triangles of figure / 2
double pABC = HalfThePerimetr(sideAB, sideBC, diagonalOfFogure);
double pDAC = HalfThePerimetr(sideDA, sideCD, diagonalOfFogure);

//* areas the triangle
double areaABC = Math.Sqrt(pABC * (pABC - sideAB) * (pABC - sideBC) * (pABC - diagonalOfFogure));
double areaDAC = Math.Sqrt(pDAC * (pDAC - sideDA) * (pDAC - sideCD) * (pDAC - diagonalOfFogure));

Console.WriteLine($"Square = {Square(areaABC, areaDAC)}");


double SideOfFigure(double x1, double y1, double x2, double y2)
{
    return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
}

double HalfThePerimetr(double side1, double side2, double diagonal)
{
    return (side1 + side2 + diagonal) / 2;
}

double Square(double area1, double area2)
{
    return area1 + area2;
}

double ReadNumber(string input)
{
    Console.Write(input);
    double result;
    while (true)
    {
        if (double.TryParse(Console.ReadLine(), out result))
        {
            return result;
        }
        else
        {
            Console.WriteLine("Couldn't parse a number. Please, try again");
        }
    }
}