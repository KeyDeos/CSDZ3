namespace CSDZ3;

public class Square
{
    public  char Block{get;set;}

    public  int Lenght
    {
        set;
        get;
    }
    private char[,] square;

    public Square(int lenght, char block)
    {
        if (lenght < 3)
            throw new ArgumentException("Lenght должно быть больше 3-х");
        
        Lenght = lenght;
        Block = block;
        square = new char[Lenght, Lenght];
    }

    public void Build()
    {
        
        for (int i = 0; i < Lenght; i++)
        {

            for (int j = 0; j < Lenght; j++)
            {
                if (i==0||j==0||i == Lenght - 1||j == Lenght - 1){square[i,j] = Block;}
                else{square[i,j] = ' ';}
                
            }
        }
    }

    public void Show()
    {
        for (int i = 0; i < Lenght; i++)
        {

            for (int j = 0; j < Lenght; j++)
            {
                
                    Console.Write(square[i,j]+" ");

            }
            Console.WriteLine();
        }
    }
        
    }
