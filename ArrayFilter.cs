namespace CSDZ3;

public class ArrayFilter
{
    
    private int[] _array;       
    private int[] _filterArray;
    private static int ArrayLenght = 10;
    private static int FilterLenght = 5;
    
    public void GenerateArrays()
    {
        Random random = new Random();

        _array = new int[ArrayLenght];
        _filterArray = new int[FilterLenght];

        for (int i = 0; i < _array.Length; i++)
            _array[i] = random.Next(0, 21);   // 0..50 включительно

        _filterArray = new int[FilterLenght];
        HashSet<int> unique = new HashSet<int>();

        // Набираем 5 разных чисел
        while (unique.Count < FilterLenght)
            unique.Add(random.Next(0, 20));

        int idx = 0;
        foreach (int val in unique)
            _filterArray[idx++] = val;
    }

    
    public int[] Filter()
    {
        return _array.Where(x => !_filterArray.Contains(x)).ToArray();
    }

   
    public void ShowArrays()
    {
        Console.WriteLine("Оригинальный массив:   " + string.Join(" ", _array));
        Console.WriteLine("Массив для фильтрации: " + string.Join(" ", _filterArray));
    }
}
