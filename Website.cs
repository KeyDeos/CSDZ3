namespace CSDZ3;

public class Website : aInfoObject
{
    private string _path;      // путь к сайту
    private string _ipAddress; // IP-адрес сайта
   

    public override void InputData()
    {
        base.InputData();

        Console.Write("Введите путь к сайту (URL): ");
        _path = Console.ReadLine();

        Console.Write("Введите описание сайта: ");
        _description = Console.ReadLine();

        Console.Write("Введите IP-адрес сайта: ");
        _ipAddress = Console.ReadLine();
    }

    public override void PrintData()
    {
        base.PrintData();

        Console.WriteLine("Путь:      " + _path);
        Console.WriteLine("Описание:  " + _description);
        Console.WriteLine("IP-адрес:  " + _ipAddress);
    }

    // Доступ к полям через методы
    public void SetPath(string path) { _path = path; }
    public string GetPath() { return _path; }



    public void SetIpAddress(string ip) { _ipAddress = ip; }
    public string GetIpAddress() { return _ipAddress; }
}