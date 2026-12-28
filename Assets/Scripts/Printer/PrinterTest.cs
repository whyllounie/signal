using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PrinterTest : MonoBehaviour
{
    [Header("Paper")]
    [SerializeField] private TMP_Text text;
    [SerializeField] private GameObject paper;
    
    [Header("Printer")]
    [SerializeField] private GameObject printPot;
    
    void Start()
    {
        Print("asd");
    }
    
    // void Update()
    // {
    //         
    // }

    private void Print(string sentence)
    {
        GameObject newPaper = Instantiate(paper, printPot.transform);
        TMP_Text newText = Instantiate(text, printPot.transform);
        // newText.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        newPaper.transform.position += Vector3.down * 0.2f;
        newText.transform.position += Vector3.down * 0.2f;
        newText.text = sentence;
    }
}
