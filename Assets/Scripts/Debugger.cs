using UnityEngine;

public static class Debugger
{
    public static bool EnableLogs = true;

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void Log(MessageType type, GameObject obj, string extra = "")
    {
        if (!EnableLogs)
        {
            return;
        }

        switch (type)
        {
            case MessageType.MissingComponent:
                Debug.LogWarning($"[MISSING COMPONENT] У объекта {obj.name} отсутствует компонент {extra}", obj);
                break;

            case MessageType.NullReference:
                Debug.LogError($"[NULL] Объект {obj.name} содержит null ссылку: {extra}", obj);
                break;

            case MessageType.Custom:
                Debug.Log($"[INFO] {extra}", obj);
                break;
        }
    }

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void Log(string extra = "")
    {
        if (!EnableLogs)
        {
            return;
        }

        Debug.Log($"[INFO] {extra}");

    }

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void CheckNull<T>(T obj, GameObject owner, string fieldName) where T : class
    {
        if (obj == null)
        {
            Debug.LogWarning($"[WARNING] У объекта {owner.name} отсутствует ссылка: {fieldName}", owner);
        }
    }

    public enum MessageType
    {
        MissingComponent,
        NullReference,
        Custom
    }
}
