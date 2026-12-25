static class ReportFile
{
    // Отчёт по всем строкам журнала. Если в строке ошибка, вместо неё в отчёт
    // попадает «Строка N: » и сообщение исключения. Строки нумеруются с 1.
    public static List<string> Build(string[] lines)
    {
        List<string> report = new List<string>();
        for (int i = 0; i < lines.Length; i++)
        {
            try
            {
                report.Add(RowFormatter.FormatRow(lines[i]));
            }
            catch (FormatException e)
            {
                report.Add("Строка " + (i + 1) + ": " + e.Message);
            }
        }
        return report;
    }

    // Записывает отчёт в файл, прежнее содержимое заменяется.
    // Возвращает true, если получилось; при ошибке ввода-вывода (например, нет папки) — false.
    public static bool Save(string path, List<string> report)
    {
        try
        {
            File.WriteAllLines(path, report);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }
}