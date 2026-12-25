static class RowFormatter
{
    // Строка отчёта: «Команда 1 (Ахметова, Ким): 95», где 95 — среднее трёх баллов,
    // округлённое до целого через Math.Round.
    // Если полей не 5, бросает FormatException «полей 4, а нужно 5».
    // Исключение из ParseScore здесь не ловится.
    public static string FormatRow(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 5)
            throw new FormatException("полей " + parts.Length + ", а нужно 5");

        string team = parts[0].Trim();
        string members = parts[1].Trim();

        int first = ScoreParser.ParseScore(parts[2]);
        int second = ScoreParser.ParseScore(parts[3]);
        int third = ScoreParser.ParseScore(parts[4]);

        double average = (first + second + third) / 3.0;
        return "Команда " + team + " (" + members + "): " + Math.Round(average);
    }
}