static class ScoreParser
{
    // Балл из текста. Пустая строка или одни пробелы — работа не сдана, это 0.
    // Если это не целое число от 0 до 100, бросает FormatException «неверный балл: » и текст поля.
    public static int ParseScore(string text)
    {
        string trimmed = text.Trim();
        if (trimmed == "")
            return 0;                                      // работа не сдана

        int score;
        if (!int.TryParse(trimmed, out score))
            throw new FormatException("неверный балл: " + trimmed);   // не число
        if (score < 0 || score > 100)
            throw new FormatException("неверный балл: " + trimmed);   // вне диапазона 0–100

        return score;
    }
}