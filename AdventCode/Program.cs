  namespace AdventCode;

  class Program
  {
      static void Main()
      {
          List<ISubProgram> programs = new List<ISubProgram>
          {
              new DialDecipher(),
          };
            
          Console.Clear();
          Console.WriteLine("========================================");
          Console.WriteLine("      MULTI-PROGRAM CONSOLE APP");
          Console.WriteLine("========================================");
                
          for (int i = 0; i < programs.Count; i++)
          {
              Console.WriteLine($"{i + 1}. {programs[i].Name}");
          }
          Console.WriteLine("0. Exit");
          Console.WriteLine("========================================");
          Console.Write("Select a program (0-{0}): ", programs.Count);

          var input = Console.ReadLine();

          if (int.TryParse(input, out int choice))
          {
              if (choice == 0)
              {
                  Console.WriteLine("Goodbye!");
              }
              else if (choice > 0 && choice <= programs.Count)
              {
                  try 
                  {
                      programs[choice - 1].Run(@"C:\Users\Legion\OneDrive\Документи\AdventCode_Dec1.txt");
                  }
                  catch (Exception ex)
                  {
                      Console.WriteLine($"\nError running program: {ex.Message}");
                      Console.ReadKey();
                  }
              }
              else
              {
                  Console.WriteLine("Invalid selection. Press any key...");
                  Console.ReadKey();
              }
          }
          else
          {
              Console.WriteLine("Please enter a number. Press any key...");
              Console.ReadKey();
          }
      }
  }