using System;
using System.IO;


namespace teoria_lab4;

public static class Utils
{
    public static string[] readFile(string filePath)
    {
        using StreamReader reader = new(filePath);

        string text = reader.ReadToEnd();

        return text.Split("\n");
    }
}
