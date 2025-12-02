namespace AdventCode;

public interface ISubProgram
{
    string Name { get; }
    
    void Run(string? filePath = null);
}