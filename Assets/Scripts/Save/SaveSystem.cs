using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string SavePath => Application.persistentDataPath + "/savefile.json";

    public static void Save(SaveData data,int slot) {
        string json =JsonUtility.ToJson(data,true);
        File.WriteAllText(GetSavePath(slot), json);
    }

    public static SaveData Load(int slot) {
        string path = GetSavePath(slot);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data;
        }
        else {
            return null;
        }
    }

    public static bool HasSave(int slot) {
        return File.Exists(GetSavePath(slot));
    }

    public static void DeleteSave() {
        if (File.Exists(SavePath)) {
            File.Delete(SavePath);
        }
    }

    private static string GetSavePath(int slot) {
        return Application.persistentDataPath + $"/save_{slot}.json";
    }
}
