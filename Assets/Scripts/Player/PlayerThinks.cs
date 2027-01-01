using System;
using UnityEngine;

public class PlayerThinks : MonoBehaviour
{
    [SerializeField] private Subtitles subtitles;
    
    [SerializeField] private AdminTerminal admin;
    
    [SerializeField] private string hint1 = "I see my terminal";
    [SerializeField] private string hint2 = "should I text 'help'?";

    private void OnEnable()
    {
        admin.OnNextCommand += ShowHint;
    }

    private void OnDisable()
    {
        admin.OnNextCommand -= ShowHint;
    }

    private void ShowHint()
    {
        subtitles.Enable(hint1);
        Debug.Log(hint1);
    }
}
