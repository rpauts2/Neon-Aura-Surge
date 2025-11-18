using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static readonly string SAVE_FOLDER = Application.persistentDataPath + "/saves/";
    private const string SAVE_EXTENSION = ".save";

    public static void Initialize()
    {
        if (!Directory.Exists(SAVE_FOLDER))
        {
            Directory.CreateDirectory(SAVE_FOLDER);
        }
    }

    public static void Save(string fileName, object saveData)
    {
        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(SAVE_FOLDER + fileName + SAVE_EXTENSION, json);
    }

    public static T Load<T>(string fileName) where T : new()
    {
        string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            return JsonUtility.FromJson<T>(json);
        }
        return new T();
    }

    public static bool SaveExists(string fileName)
    {
        return File.Exists(SAVE_FOLDER + fileName + SAVE_EXTENSION);
    }
}