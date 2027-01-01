using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AdminTerminal : MonoBehaviour
{
    string tip1 = "WELCOME, NEW EMPLOYEE";
    string tip2 = "Your terminal awaits input.\nType 'help' to proceed.";
    
    private string adminAnswer = "ERROR";

    private string _adminCommand = "keep";
    
    private TerminalManager _terminalManager;
    
    public TMP_Text _adminText;
    private string _start = "[ADMIN]";
    
    [SerializeField] private Subtitles _subtitles;
    
    public event Action OnNextCommand;

    void Start()
    {
        _terminalManager = GameObject.FindGameObjectWithTag("TerminalManager").GetComponent<TerminalManager>();

        if (_adminText != null)
        {
            _adminText.text = _start + " " + tip1 +  "\n" + tip2;
        }
    }
    
    void Update()
    {
        if (_terminalManager == null || _adminText == null)
            return;
        
        _adminCommand = _terminalManager.getAdminCommand();

        if (!String.IsNullOrEmpty(_adminCommand))
        {
            switch (_adminCommand)
            {
                case "simplify":
                    adminAnswer = "Request has been accepted, question was simplified";
                    break;
                case "keep":
                    adminAnswer = "Request has been accepted, question was keep";
                    break;
                case "next":
                    adminAnswer = "Good job for today, see you tomorrow";
                    ExecuteCommand();
                    // _subtitles.Enable("Thanks");
                    break;
                default:
                    break;
            }
            Debug.Log(adminAnswer);
            _adminText.text = $"{_start} {adminAnswer}";
        }
    }

    public void ExecuteCommand()
    {
        Debug.Log("Work!");
        
        OnNextCommand?.Invoke();
    }
}
