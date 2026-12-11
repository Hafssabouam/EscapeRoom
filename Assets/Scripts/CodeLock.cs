using System.Collections.Generic;

public enum CodeResult
{
    Incomplete,
    Wrong,
    Correct,
    AlreadySolved
}

// Qwa3ed dyal l code f class C# 3adia (bla MonoBehaviour)
public class CodeLock
{
    private readonly List<int> code;
    private readonly List<int> entered = new List<int>();

    public bool IsSolved { get; private set; }

    public IReadOnlyList<int> Entered
    {
        get { return entered; }
    }

    public int Length
    {
        get { return code.Count; }
    }

    public CodeLock(IEnumerable<int> correctCode)
    {
        code = new List<int>(correctCode);
    }

    public CodeResult Press(int digit)
    {
        if (IsSolved) return CodeResult.AlreadySolved;

        if (entered.Count >= code.Count)
            entered.Clear();

        entered.Add(digit);

        if (entered.Count < code.Count)
            return CodeResult.Incomplete;

        for (int i = 0; i < code.Count; i++)
        {
            if (entered[i] != code[i])
                return CodeResult.Wrong;
        }

        IsSolved = true;
        return CodeResult.Correct;
    }

    public void Clear()
    {
        entered.Clear();
    }
}
