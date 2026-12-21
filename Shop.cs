namespace CSDZ3;

public class Shop : aContactObject
{
    private string _address; // адрес магазина
  

    public override void InputData()
    {
        base.InputData();

        Console.Write("Введите адрес магазина: ");
        _address = Console.ReadLine();
        
    }

    public override void PrintData()
    {
        base.PrintData();

        Console.WriteLine("Адрес:     " + _address);
        Console.WriteLine("Профиль:   " + _description);
    }

    // Доступ к полям через методы
    public void SetAddress(string address) { _address = address; }
    public string GetAddress() { return _address; }

    public void SetProfile(string profile) { _description = profile; }
    public string GetProfile() { return _description; }
}