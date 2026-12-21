namespace CSDZ3;

public class Journal : aContactObject
{
    private int _foundationYear; // год основания

    public override void InputData()
    {
        base.InputData();

        Console.Write("Введите год основания журнала: ");
        _foundationYear = int.Parse(Console.ReadLine());
    }

    public override void PrintData()
    {
        base.PrintData();

        Console.WriteLine("Год основания: " + _foundationYear);
    }

    // Доступ к полю через методы
    public void SetFoundationYear(int year) { _foundationYear = year; }
    public int GetFoundationYear() { return _foundationYear; }
}