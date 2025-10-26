using System;
using System.IO;
using UnityEngine;

public static class DiskLogger
{
    private static string logFilePath;
    private static StreamWriter logWriter;

    static DiskLogger()
    {
        // Set path in persistent data folder
        logFilePath = Path.Combine(Application.persistentDataPath, "UnityLobbyLogs.txt");
        logWriter = new StreamWriter(logFilePath, true) { AutoFlush = true };
        Log($"--- Logging started at {DateTime.Now} ---");
    }

    public static void Log(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string line = $"[{timestamp}] [INFO] {message}";
        Debug.Log(line);
        logWriter.WriteLine(line);
    }

    public static void LogWarning(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string line = $"[{timestamp}] [WARN] {message}";
        Debug.LogWarning(line);
        logWriter.WriteLine(line);
    }

    public static void LogError(string message, string stackTrace = null)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string line = $"[{timestamp}] [ERROR] {message}";
        Debug.LogError(line);
        logWriter.WriteLine(line);
        if (!string.IsNullOrEmpty(stackTrace))
        {
            logWriter.WriteLine(stackTrace);
        }
    }

    public static void Close()
    {
        if (logWriter != null)
        {
            Log($"--- Logging ended at {DateTime.Now} ---");
            logWriter.Close();
            logWriter = null;
        }
    }

}
