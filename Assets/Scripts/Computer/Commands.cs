using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Commands : MonoBehaviour
{
    public Dictionary<string, string> commandsAns = new Dictionary<string, string>
    {
        {"hello", "hi"},
        {"cd", @"'home:\\'"},
        // {"quill", "editing..."},
        {"stats", "Q3: 70%"},
    };

    // public Dictionary<string, string> commandsAdmin = new Dictionary<string, string>
    // {
    //     {"simplify", "request has been send to admin"},
    //     {"keep", "request has been send to admin"},
    //     {"next", "request has been send to admin"}
    // };

    public Dictionary<string, string> lateCommandsAns = new Dictionary<string, string>
    {
        {"cls", "cleaning the terminal..."},
        {"connect", "connecting..."},
        {"help", "in process"},
        // {"ved", "editing..."}
    };

    public string DoCommand(string command)
    {
        foreach (string key in commandsAns.Keys)
        {
            if (command == key)
            {
                return commandsAns[command];
            }
        }

        foreach (string key in lateCommandsAns.Keys)
        {
            if (command == key)
            {
                return lateCommandsAns[command];
            }
        }
        
        return "ERROR";
    }
}
