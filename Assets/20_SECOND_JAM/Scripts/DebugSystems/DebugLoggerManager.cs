using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugLoggerManager : MonoBehaviour
{
    [SerializeField, InlineEditor]
    private DebugSettingsConfigSO _debugConfig;
    private static readonly Dictionary<DebuggerType, DebugLogger> _debugLoggers = new ();

    private void Awake()
    {
        // Populate dictionary from serialized list
        foreach (DebugSettingsConfigSO.DebuggerEntry entry in _debugConfig.DebugLoggerList.Where(entry => !_debugLoggers.ContainsKey(entry.debuggerType)))
            _debugLoggers.Add(entry.debuggerType, entry.debugLogger);
    }

    [Button]
    public static void PrintSeparator() => Debug.Log("---------------");

    public static void DebugLog(object message, Object owner, DebuggerType debugger = DebuggerType.Default, DebuggerMessageType messageType = DebuggerMessageType.Default)
    {
        if (_debugLoggers.TryGetValue(debugger, out DebugLogger dl))
            dl.DebugLog(message, owner, messageType);
    }

    public static void DebugLog(bool log, object message, Object owner, DebuggerType debugger = DebuggerType.Default, DebuggerMessageType messageType = DebuggerMessageType.Default)
    {
        if (log)
            DebugLog(message, owner, debugger, messageType);
    }
}
