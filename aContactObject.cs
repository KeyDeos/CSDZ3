namespace CSDZ3;

public abstract class aContactObject : aInfoObject
{
    
    protected string _phone;       // контактный телефон
    protected string _email;       // контактный e-mail

    public override void InputData()
    {
        base.InputData(); // ввод названия из базового класса

        Console.Write("Введите описание: ");
        _description = Console.ReadLine();

        Console.Write("Введите контактный телефон: ");
        _phone = Console.ReadLine();

        Console.Write("Введите контактный e-mail: ");
        _email = Console.ReadLine();
    }

    public override void PrintData()
    {
        base.PrintData(); // вывод названия из базового класса

        Console.WriteLine("Описание:  " + _description);
        Console.WriteLine("Телефон:   " + _phone);
        Console.WriteLine("E-mail:    " + _email);
    }

    // Доступ к полям через методы
    public void SetDescription(string description) { _description = description; }
    public string GetDescription() { return _description; }

    public void SetPhone(string phone) { _phone = phone; }
    public string GetPhone() { return _phone; }

    public void SetEmail(string email) { _email = email; }
    public string GetEmail() { return _email; }
}