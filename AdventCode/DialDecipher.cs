namespace AdventCode;

public class DialDecipher : ISubProgram
{
    public string Name { get; } = "Dial Decipher(Day 1)";

    public void Run(string? filePath = null)
    {
        var path = filePath;
        if (filePath is null || !File.Exists(filePath))
        {
            Console.Write("Please enter a file name: ");
            path = Console.ReadLine();
            if (path is null || !File.Exists(path))
            {
                Console.WriteLine("File not found. Press any key to return to the menu...");
                Console.ReadKey();
                return;
            }
        }

        try

        {
            Console.WriteLine($"Reading file: {path}");
            using var sr = new StreamReader(path!);
            string? line;
            short currentNumber = 50;
            long zeroCount = 0;
            while ((line = sr.ReadLine()) != null)
            {
                if (line[0] == 'L')
                {
                    var rotationLenth = int.Parse(line[1..]);
                    currentNumber = (short)((currentNumber - rotationLenth + 100) % 100);
                }
                else
                {
                    var rotationLenth = int.Parse(line[1..]);
                    currentNumber = (short)((currentNumber + rotationLenth) % 100);
                }

                if (currentNumber == 0)
                {
                    zeroCount++;
                }
            }

            Console.WriteLine($"Zeros counted :{zeroCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
        }

        Console.WriteLine("Finished reading file. Press any key to return to the menu...");
        Console.ReadKey();
    }
}