using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "Debug Settings SO", menuName = "[dennen SOs]/Debug Settings SO")]
public class DebugSettingsConfigSO : ScriptableObject
{
    [field: SerializeField, BoxGroup("Debug Logging")]
    public List<DebuggerEntry> DebugLoggerList { get; private set; } = new List<DebuggerEntry>();

    private void OnEnable()
    {
        InitializeDebugLoggerList();
    }

    private void InitializeDebugLoggerList()
    {
        DebugLoggerList ??= new List<DebuggerEntry>();

        Array debuggerTypes = Enum.GetValues(typeof(DebuggerType));

        // Remove any entries that are not in the enum anymore
        DebugLoggerList.RemoveAll(entry => !Enum.IsDefined(typeof(DebuggerType), entry.debuggerType));

        foreach (DebuggerType type in debuggerTypes)
        {
            if (!DebugLoggerList.Exists(entry => entry.debuggerType == type))
                DebugLoggerList.Add(new DebuggerEntry { debuggerType = type, debugLogger = new DebugLogger(type) });
        }
    }


    [Serializable]
    public class DebuggerEntry
    {
        public DebuggerType debuggerType;
        [HideLabel] public DebugLogger debugLogger;
    }
}

public enum DebuggerType
{
    Default,
    TESTING,
    Systems,
}

public enum DebuggerMessageType
{
    Default,
    Warning,
    Error
}
