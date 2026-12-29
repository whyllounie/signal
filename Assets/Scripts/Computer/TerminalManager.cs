using UnityEngine;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class TerminalManager : MonoBehaviour
{
    [SerializeField] private string _start;
    [SerializeField] private const int MaxCommandLength = 416;

    [SerializeField] private Commands _commands = new Commands();
    private string _commandAnswer = "";
    private bool _editing = false;

    private List<string> _connectingAnswer = new List<string>
    {
        "===POWERED BY VECTRA OS===",
        "------------------",
        "Available Servers:",
        "H-801: offline",
        "H-802: online",
        "------------------",
    };

    private List<string> _helpAnswer = new List<string>
    {
        "===VECTRA OS HELP===",
        "-----------------",
        "'connect' - to see the",
        " conection list",
        "'cls' - to clean terminal",
        "'stats' - check hard in %",
        "'next' - to continue day",
    };
    
    private string _command;
    public List<string> lateCommand;
    public TMP_Text terminalText;
    
    //test
    private string _adminCommand = "";
    
    public string getAdminCommand()
    {
        string command = _adminCommand;
        _adminCommand = "";

        return command;
    }
    //
    //test2
    private string _toPrint = "";
    
    public string getToPrint()
    {
        string cleanPrint = _toPrint.TrimStart("print ");
        return cleanPrint;

    }
    //
    
    void Start()
    {
        _start = @"home:\\>";
        _command = "";
        lateCommand = new List<string>();
    }
    
    void Update()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b') // backspace
            {
                if (_command.Length > 0) //
                {
                    _command = _command.Substring(0, _command.Length - 1);
                }
            }
            
            else if (c == '\n' || c == '\r') // чтобы второй символ (\n или \r) не сбрасывал lateCommand
            {
                string cleanCommand = _command.Trim();

                if (cleanCommand.Length > 0)
                {
                    if (cleanCommand.StartsWith("print"))
                    {
                        _toPrint = cleanCommand;
                    }
                    else{
                        _commandAnswer = _commands.DoCommand(cleanCommand);
                        
                        switch (cleanCommand)
                        {
                            case "cls":
                                lateCommand.Clear();
                                break;
                            
                            case "stats":
                                lateCommand.Add(_start + cleanCommand);
                                lateCommand.Add(_commandAnswer);
                                break;
                           
                            case "help":
                                lateCommand.Add(_start + cleanCommand);
                                lateCommand.AddRange(_helpAnswer);
                                break;
                            
                            case "connect":
                                lateCommand.Add(_start + cleanCommand);
                                lateCommand.AddRange(_connectingAnswer);
                                break;
                            
                            //admin commands
                            case "keep":
                                _adminCommand = "keep";
                                break;
                            
                            case "simplify":
                                _adminCommand = "simplify";
                                break;
                            
                            case "next":
                                _adminCommand = "next";
                                break;
                                
                            
                            default:
                                lateCommand.Add(_start + cleanCommand);
                                lateCommand.Add(_commandAnswer);
                                break;
                        }
                        _command = "";
                    }
                    _command = "";
                }
            }
            
            else if (_command.Length < MaxCommandLength)// любой обычный символ но если строка не привышает лимитов
            {
                _command += c;
            }
        }

        if (lateCommand.Count > 0)
        {
            if (lateCommand.Count >= 15)
            {
                lateCommand.RemoveAt(0);
                terminalText.text =
                    String.Join("\n", lateCommand) +
                    $"\n{_start}{_command}";
            }
            else
            {
                terminalText.text =
                    String.Join("\n", lateCommand) + //
                    $"\n{_start}{_command}"; //
                
            }
        }
        else
        {
                terminalText.text = $"{_start}{_command}";
        }
    }
}
