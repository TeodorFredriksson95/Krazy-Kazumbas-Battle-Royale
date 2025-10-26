using System;
using UnityEngine;

public class DebugCommandBase
{
    private string m_CommandID;
    private string m_CommandDescription;
    private string m_CommandFormat;

    public string commandID => m_CommandID;
    public string commandDescription => m_CommandDescription;
    public string commandFormat => m_CommandFormat;

    public DebugCommandBase(string id, string description, string format)
    {
        m_CommandID = id;
        m_CommandDescription = description;
        m_CommandFormat = format;
    }
}

public class DebugCommand : DebugCommandBase
{
    private Action m_Command;
    public DebugCommand(string id, string description, string format, Action command) : base (id, description, format)
    {
        m_Command = command;
    }

    public void Invoke()
    {
        m_Command.Invoke();
    }
}

public class DebugCommand<T> : DebugCommandBase
{
    private Action<T> m_Command;
    public DebugCommand(string id, string description, string format, Action<T> command) : base(id, description, format)
    {
        m_Command = command;
    }

    public void Invoke(T value)
    {
        m_Command.Invoke(value);
    }
}
public class DebugCommand<T, I> : DebugCommandBase
{
    private Action<T, I> m_Command;
    public DebugCommand(string id, string description, string format, Action<T, I> command) : base(id, description, format)
    {
        m_Command = command;
    }

    public void Invoke(T value1, I value2)
    {
        m_Command.Invoke(value1, value2);
    }
}
