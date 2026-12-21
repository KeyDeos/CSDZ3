namespace CSDZ3;

public abstract class aInfoObject
{
    protected string _name;
    protected string _description;
    public virtual void InputData()
    {
        Console.Write("Введите название: ");
        _name = Console.ReadLine();
    }
    
    public virtual void PrintData()
    {
        Console.WriteLine("Название:  " + _name);
    }
    
    public void SetName(string name) { _name = name; }
    public string GetName() { return _name; }
    
    public void SetDescription(string description) { _description = description; }
    public string GetDescription() { return _description; }
}