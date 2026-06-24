using System;
using System.Text;

namespace C42.DataService;

public class SqlScriptCleaner
{
        public static string Clean(string sqlScript)
    {
        if (string.IsNullOrEmpty(sqlScript))
            return sqlScript;

        var result = new StringBuilder();
        var inStringLiteral = false;
        var inLineComment = false;
        var inBlockComment = false;
        var stringQuoteChar = '\'';

        for (var i = 0; i < sqlScript.Length; i++)
        {
            var c = sqlScript[i];
            var nextChar = i + 1 < sqlScript.Length ? sqlScript[i + 1] : '\0';

            // Обработка строковых литералов
            if (!inLineComment && !inBlockComment)
            {
                if ((c == '\'' || c == '"') && !inStringLiteral)
                {
                    inStringLiteral = true;
                    stringQuoteChar = c;
                    result.Append(c);
                    continue;
                }
                else if (inStringLiteral && c == stringQuoteChar)
                {
                    // Проверка на экранирование ('' внутри строки)
                    if (nextChar == stringQuoteChar)
                    {
                        result.Append(c);
                        result.Append(nextChar);
                        i++; // Пропускаем следующий символ
                        continue;
                    }
                    inStringLiteral = false;
                    result.Append(c);
                    continue;
                }
            }

            // Если мы внутри строкового литерала, просто добавляем символы
            if (inStringLiteral)
            {
                result.Append(c);
                continue;
            }

            // Обработка однострочных комментариев
            if (!inBlockComment && !inLineComment && c == '-' && nextChar == '-')
            {
                inLineComment = true;
                i++; // Пропускаем следующий символ
                continue;
            }

            // Обработка многострочных комментариев
            if (!inLineComment && !inBlockComment && c == '/' && nextChar == '*')
            {
                inBlockComment = true;
                i++; // Пропускаем следующий символ
                continue;
            }

            if (inBlockComment && c == '*' && nextChar == '/')
            {
                inBlockComment = false;
                i++; // Пропускаем следующий символ
                continue;
            }

            // Если мы внутри комментария, пропускаем символы
            if (inLineComment || inBlockComment)
            {
                // Для однострочного комментария проверяем конец строки
                if (inLineComment && c is '\n' or '\r')
                {
                    inLineComment = false;
                    result.Append(c);
                }
                continue;
            }

            // Сжимаем множественные пробелы и табуляции
            if (c is ' ' or '\t')
            {
                // Добавляем только один пробел, если предыдущий символ не пробел
                if (result.Length > 0 && result[^1] != ' ')
                {
                    result.Append(' ');
                }
                continue;
            }

            // Добавляем все остальные символы
            result.Append(c);
        }

        // Финальная чистка: удаляем пробелы в начале и конце строк
        var lines = result.ToString().Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
        var finalResult = new StringBuilder();

        for (var i = 0; i < lines.Length; i++)
        {
            var trimmedLine = lines[i].Trim();
            if (!string.IsNullOrEmpty(trimmedLine) || i == lines.Length - 1)
            {
                finalResult.Append(trimmedLine);
                if (i < lines.Length - 1)
                {
                    finalResult.Append(DetectNewLineStyle(sqlScript));
                }
            }
            else if (i < lines.Length - 1 && HasNonEmptyLinesAfter(lines, i))
            {
                finalResult.Append(DetectNewLineStyle(sqlScript));
            }
        }

        return finalResult.ToString();
    }

    private static string DetectNewLineStyle(string text)
    {
        if (text.Contains("\r\n"))
            return "\r\n";
        return text.Contains('\r') ? "\r" : "\n";
    }

    private static bool HasNonEmptyLinesAfter(string[] lines, int currentIndex)
    {
        for (var i = currentIndex + 1; i < lines.Length; i++)
        {
            if (!string.IsNullOrEmpty(lines[i].Trim()))
                return true;
        }
        return false;
    }
}
