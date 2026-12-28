using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PrintManager : MonoBehaviour
{
    private string _printStr = "ERROR";
    private TerminalManager _terminalManager;
    List<string> printHistory = new List<string>();
    public TMP_Text _printText;
    private string _start = "[PRINT]";
    
    void Start()
    {
        _terminalManager = GameObject.FindGameObjectWithTag("TerminalManager").GetComponent<TerminalManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_terminalManager == null || _printText == null)
            return;

        string nextLine = _terminalManager.getToPrint();

        if (!string.IsNullOrEmpty(nextLine) && nextLine != _printStr)
        {
            _printStr = nextLine;
            printHistory.Insert(0, _printStr);
            _printText.text = string.Join("\n", printHistory);
        }
    }
}
