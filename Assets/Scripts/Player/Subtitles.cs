using System;
using TMPro;
using UnityEngine;
using System.Collections;

public class Subtitles : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private void Start()
    {
        text.gameObject.SetActive(false);

        
    }

    public void Enable(string textToEnable)
    {
        text.text = textToEnable;
        StartCoroutine(ActiveText());
    }

    private IEnumerator ActiveText()
    {
        text.gameObject.SetActive(true);
        yield return new WaitForSeconds(5);
        text.gameObject.SetActive(false);
    }
}
