using System;

struct Vector3D
{
    // Поля
    public double X;
    public double Y;
    public double Z;

    // Конструктор
    public Vector3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    // Метод множення вектора на число
    public Vector3D Multiply(double number)
    {
        return new Vector3D(X * number, Y * number, Z * number);
    }

    // Метод додавання векторів
    public Vector3D Add(Vector3D other)
    {
        return new Vector3D(
            X + other.X,
            Y + other.Y,
            Z + other.Z
        );
    }

    // Метод віднімання векторів
    public Vector3D Subtract(Vector3D other)
    {
        return new Vector3D(
            X - other.X,
            Y - other.Y,
            Z - other.Z
        );
    }

    // Виведення вектора
    public override string ToString()
    {
        return $"({X}, {Y}, {Z})";
    }
}

class Program
{
    static void Main()
    {
        Vector3D v1 = new Vector3D(2, 4, 6);
        Vector3D v2 = new Vector3D(1, 3, 5);

        Vector3D sum = v1.Add(v2);
        Vector3D difference = v1.Subtract(v2);
        Vector3D product = v1.Multiply(2);

        Console.WriteLine("Перший вектор: " + v1);
        Console.WriteLine("Другий вектор: " + v2);
        Console.WriteLine("Сума: " + sum);
        Console.WriteLine("Різниця: " + difference);
        Console.WriteLine("Множення на число: " + product);
    }
}
