using System;
using UnityEngine;
using Object = UnityEngine.Object;

[Serializable]
public class DebugLogger
{
    [SerializeField] private bool _showMessages = true;
    [SerializeField] private string _prefix;
    [SerializeField] private Color _prefixColor = Color.white;

    public void DebugLog(object message, Object owner, DebuggerMessageType messageType)
    {
        if (!_showMessages) return;

        //get the color hex of the prefix
        string hexColor = ColorUtility.ToHtmlStringRGB(_prefixColor);
        string coloredPrefix = $"<color=#{hexColor}>({_prefix})</color> ";
        string fullMessage = $"{coloredPrefix}\n{message}";

        //log the message based on the message type
        switch (messageType)
        {
            case DebuggerMessageType.Default:
                Debug.Log(fullMessage, owner);
                break;
            case DebuggerMessageType.Warning:
                Debug.LogWarning(fullMessage, owner);
                break;
            case DebuggerMessageType.Error:
                Debug.LogError(fullMessage, owner);
                break;
            default:
                Debug.Log(fullMessage, owner);
                break;
        }
    }

    public DebugLogger(DebuggerType debuggerType)
    {
        _prefix = debuggerType.ToString();
    }
}
