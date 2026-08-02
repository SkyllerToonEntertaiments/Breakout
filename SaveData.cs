using Godot;

public partial class SaveData
{
    private const string SavePath = "user://save.json";
    public int BestScore = 0, BestMinutes = 0, BestSeconds = 0;

    public static SaveData Load()
    {
        if (!FileAccess.FileExists(SavePath))
        {
            var save = new SaveData();
            save.Save();
            return save;
        }

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
        string json = file.GetAsText();
        Variant data = Json.ParseString(json);

        if (data.VariantType != Variant.Type.Dictionary)
            return new SaveData();

        var dict = data.AsGodotDictionary();

        return new SaveData
        {
            BestScore = dict.ContainsKey("BestScore") ? (int)dict["BestScore"] : 0,
            BestMinutes = dict.ContainsKey("BestMinutes") ? (int)dict["BestMinutes"] : 0,
            BestSeconds = dict.ContainsKey("BestSeconds") ? (int)dict["BestSeconds"] : 0,
        };
    }

    public void Save()
    {
        var dict = new Godot.Collections.Dictionary
        {
            { "BestScore", BestScore },
            {"BestMinutes", BestMinutes},
            {"BestSeconds", BestSeconds}
        };

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);
        file.StoreString(Json.Stringify(dict));
    }

    public void TrySetBestScore(int score)
    {
        if (score <= BestScore)
            return;

        BestScore = score;
        Save();
    }

    public void TrySetBestTime(int minutes, int seconds)
    {
        bool firstRecord = BestMinutes == 0 && BestSeconds == 0;
        bool betterTime = minutes < BestMinutes || (minutes == BestMinutes && seconds < BestSeconds);

        if (!firstRecord && !betterTime)
            return;

        BestMinutes = minutes;
        BestSeconds = seconds;
        
        Save();
    }
}