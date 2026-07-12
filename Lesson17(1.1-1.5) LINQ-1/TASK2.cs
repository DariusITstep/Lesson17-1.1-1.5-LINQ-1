namespace TASK_2;

using static System.Console;
internal class Car
{
    private string _title;
    private string _brand;
    private uint _year;

    public string Title
    {
        get => _title;
        private set =>
            _title = (string.IsNullOrWhiteSpace(value) || value.Length > 30)
            ? throw new Exception("Wrong title!") : value;
    }
    public string Brand
    {
        get => _brand;
        private set =>
            _brand = (string.IsNullOrWhiteSpace(value) || value.Length > 30)
            ? throw new Exception("Wrong brand!") : value;
    }

    public uint Year
    {
        get => _year;
        private set => _year = (value > DateTime.Today.Year || value < 1900 ? throw new Exception("Wrong year!") : value);
    }

    public Car(string title, string brand, uint year)
    {
        Title = title;
        Brand = brand;
        Year = year;
    }

    public override string ToString() { return $"Title: {Title}, Brand: {Brand}, Year: {Year}"; }
}


internal static class LINQoperations2
{
    public static Car[] CreateCarArr(int size)
    {
        if (size < 1) throw new Exception("Wrong size of cars array!");
        Car[] carArr = new Car[size];
        for (int i = 0; i < size; i++)
        {
            WriteLine($"Create {i + 1}-Car:");
            Write("Enter title: ");
            string? t = ReadLine();
            Write("Enter brand: ");
            string? b = ReadLine();

            try
            {
                Write($"Enter year");
                if (!uint.TryParse(ReadLine(), out uint y)) throw new Exception("Invalid year!");
                carArr[i] = new Car(t, b, y);
            }
            catch (Exception ex)
            {
                WriteLine($"Error: {ex.Message}");
                Array.Clear(carArr);
            }
        }
        return carArr;
    }

    public static Car[] DifferenceArrs(Car[] cars1, Car[] cars2)
    {
        return cars1.Where(c1 => !cars2.Any(c2 => c2.Brand == c1.Brand)).ToArray();
    }

    public static Car[] CrossArrs(Car[] cars1, Car[] cars2)
    {
        return cars1.Where(c1 => cars2.Any(c2 => c2.Brand == c1.Brand)).ToArray();
    }

    public static Car[] ConcatArrs(Car[] cars1, Car[] cars2)
    {
        return cars1.Concat(cars2).GroupBy(c => c.Brand).Select(g => g.First()).ToArray();
    }
}