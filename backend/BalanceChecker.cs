namespace teoria_lab4;



public class BalanceChecker
{
    private static readonly Dictionary<char, char> GroupingChars = new(){
        {'(', ')'},
        {'[', ']'},
        {'{', '}'},
    };

    public bool AreGroupingCharsBalanced(string expression)
    {
        Stack<char> groupingChars = new();
        foreach (char symbol in expression)
        {
            if (GroupingChars.ContainsKey(symbol))
            {
                groupingChars.Push(symbol);
            }
            else if (GroupingChars.ContainsValue(symbol))
            {
                if (groupingChars.Count == 0)
                {
                    return false;
                }
                if (GroupingChars[groupingChars.Pop()] != symbol)
                {
                    return false;
                }
            }
        }
        return groupingChars.Count == 0;
    }
}
