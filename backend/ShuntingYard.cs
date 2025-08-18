using System.Collections.Generic;

namespace teoria_lab4;



public class ShuntingYard
{
    private static readonly char[] _allOperators = ['|', '?', '+', '*', '&'];

    public static readonly char[] _simplifiedOperators = ['|', '*', '&'];

    private static readonly char[] _binaryOperators = ['|', '&'];

    public static int GetOperatorArity(char o)
    {
        return o switch
        {
            '&' => 2,
            '|' => 2,
            '*' => 1,
            _ => 0,
        };
    }

    private static int GetPrecedence(char c)
    {
        return c switch
        {
            '(' => 1,
            '|' => 2,
            '&' => 3,
            '?' => 4,
            '*' => 4,
            '+' => 4,
            '^' => 5,
            _ => int.MaxValue,
        };
    }

    public static string FormatRegex(string regex)
    {
        string formatedRegex = string.Empty;

        for (int i = 0; i < regex.Length; i++)
        {

            char c1 = regex[i];

            if (i + 1 < regex.Length)
            {
                char c2 = regex[i + 1];

                formatedRegex += c1;

                if (c1 != '(' && c2 != ')' && !_allOperators.Contains(c2) && !_binaryOperators.Contains(c1))
                {
                    formatedRegex += "&";
                }
            }
        }

        formatedRegex += regex[regex.Length - 1];

        return formatedRegex.Trim();
    }

    public static string InfixToPostfix(string regex)
    {
        string postfix = string.Empty;
        Stack<char> characters = new();
        string formatedRegex = FormatRegex(regex);

        foreach (char c in formatedRegex)
        {
            switch (c)
            {
                case '(':
                    characters.Push(c);
                    break;

                case ')':
                    while (characters.Peek() != '(')
                    {
                        postfix += characters.Pop();
                    }

                    characters.Pop();
                    break;

                default:
                    while (characters.Count > 0)
                    {
                        char peekedChar = characters.Peek();
                        int peekedCharPrecedence = GetPrecedence(peekedChar);
                        int currentCharPrecedence = GetPrecedence(c);

                        if (peekedCharPrecedence >= currentCharPrecedence)
                        {
                            postfix += characters.Pop();
                        }
                        else
                        {
                            break;
                        }
                    }
                    characters.Push(c);
                    break;
            }
        }

        while (characters.Count > 0)
        {
            postfix += characters.Pop();
        }

        return postfix;
    }

    public static string SimplifyPostfix(string postfix)
    {
        string simplifiedPostfix = string.Empty;
        char currentChar;
        char previousChar;

        for (int i = 0; i < postfix.Length; i++)
        {
            currentChar = postfix[i];
            switch (currentChar)
            {
                case '+':
                    previousChar = postfix[i - 1];
                    if (_simplifiedOperators.Contains(previousChar))
                    {
                        simplifiedPostfix += simplifiedPostfix;
                    }
                    else
                    {
                        simplifiedPostfix += previousChar;
                    }
                    simplifiedPostfix += "*&";
                    break;
                case '?':
                    simplifiedPostfix += "ε|";
                    break;
                default:
                    simplifiedPostfix += currentChar;
                    break;
            }

        }



        return simplifiedPostfix;
    }
}
