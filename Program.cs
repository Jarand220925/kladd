namespace kladd;


///
/// Ferdig 21:12
/// svar = 6932 

class Program
{
    static async Task Main(string[] args)
    {
        var fileName = "./input.txt";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("Couldn't find the file");
            return;
        }

        var instructions = await File.ReadAllLinesAsync(fileName);

        IEnumerable<Instruction> parsedInstructions = instructions.Select(instruction => new Instruction(instruction[0], int.Parse([..instruction.Skip(1)])));


        int dialPosition = 50;
        bool isAtZero;
        if (dialPosition == 0)
        {
            isAtZero = true;
        }
        const int MIN_VAL = 0;
        const int MAX_VAL = 99;
        int count = 0;

        //Index blir ikke brukt til å løse oppgaven.
        int index = 0;

        index -= (MAX_VAL+1);
        index -= (MAX_VAL+1);
        index -= (MAX_VAL+1);
        Console.WriteLine($"index: {index}");

        foreach (var inst in parsedInstructions)
        {
            //if (Math.Floor((double)inst.Amounts / (MAX_VAL + 1)) > 0) count += (int)Math.Floor((double)inst.Amounts / (MAX_VAL + 1));
            int turnAmounts = inst.Amounts > MAX_VAL ? inst.Amounts % (MAX_VAL + 1) : inst.Amounts;
            int turnAmountModulo = inst.Amounts > MAX_VAL ? inst.Amounts % (MAX_VAL + 1) : 0;
            //Console.WriteLine($"turnAmountModulo: {turnAmountModulo}");
            if (inst.Amounts > MAX_VAL)
            {
                int everyHundred = inst.Amounts;
                int addToCount = 0;
                for (int i = 1; everyHundred > MAX_VAL; i++)
                {
                    everyHundred -= (MAX_VAL + 1);
                    addToCount = i;
                }
                count += addToCount;
                Console.WriteLine($"Count of times passed zero: {addToCount} when rotations at {inst.Amounts}");
            }
            if (inst.Direction == 'L')
            {
                isAtZero = dialPosition != 0 ? false : true;
                Console.WriteLine($"DialPosition: {dialPosition}");
                Console.WriteLine($"isAtZero: {isAtZero}");
                int dec = dialPosition - turnAmounts;
                if (dec < MIN_VAL)
                {
                    dialPosition = MAX_VAL + dec +1;
                    if (dialPosition != 0 && !isAtZero)
                    {
                        count++;
                        Console.WriteLine($"When initially isAtZero == {isAtZero} count++");
                    }
                }
                else dialPosition -= turnAmounts;
            }
            else
            {
                int sum = dialPosition + turnAmounts;
                if (sum > MAX_VAL)
                {
                    
                    dialPosition = sum - MAX_VAL - 1;
                    if (dialPosition != 0)
                    {
                        count++;
                    }
                }
                else dialPosition += turnAmounts;
            }
            if (dialPosition == 0) count++;
            //if (turnAmountModulo > 0) count =+ turnAmountModulo;
        }

        Console.WriteLine($"dial is at: {dialPosition}");
        Console.WriteLine($"times at 0 after rotation:{count}");
    }
    
    public record Instruction(char Direction, int Amounts);
}