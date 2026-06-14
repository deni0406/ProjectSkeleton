namespace TheAdventure.Services;

public static class HighScoreService
{
    private const string FileName = "highscore.txt";

    public static int LoadHighScore()
    {
        if (!File.Exists(FileName))
        {
            return 0;
        }

        var text = File.ReadAllText(FileName);

        return int.TryParse(text, out var score)
            ? score
            : 0;
    }

    public static void SaveHighScore(int score)
    {
        var currentHighScore = LoadHighScore();

        if (score > currentHighScore)
        {
            File.WriteAllText(
                FileName,
                score.ToString()
            );
        }
    }
}