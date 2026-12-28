using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ReceiptPrinter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text receiptText;
    [SerializeField] private RectTransform paperRect;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip tickClip;

    [Header("Settings")]
    [SerializeField] private float charDelay = 0.025f;
    [SerializeField] private float linePause = 0.12f;
    [SerializeField] private float scrollSpeed = 12f;
    [SerializeField] private float extraLineStep = 2f;
    [SerializeField] private float maxDropY = -600f; // Лимит, чтобы лента не улетала в бесконечность

    private readonly Queue<string> _lineQueue = new Queue<string>();
    private float _startDropY;
    private float _targetDropY;
    private bool _isPrinting;

    private void Start()
    {
        receiptText.text = string.Empty;
        receiptText.maxVisibleCharacters = 0;

        _startDropY = paperRect.anchoredPosition.y;
        _targetDropY = _startDropY;

        if (audioSource != null)
        {
            audioSource.loop = false;
        }
    }

    private void Update()
    {
        if (paperRect == null) return;

        Vector2 pos = paperRect.anchoredPosition;
        pos.y = Mathf.Lerp(pos.y, _targetDropY, Time.deltaTime * scrollSpeed);
        paperRect.anchoredPosition = pos;
    }

    public void PrintLine(string line)
    {
        if (line == null) return;

        _lineQueue.Enqueue(line);
        if (!_isPrinting)
        {
            StartCoroutine(PrintRoutine());
        }
    }

    public void ClearReceipt()
    {
        StopAllCoroutines();
        _lineQueue.Clear();
        _isPrinting = false;

        receiptText.text = string.Empty;
        receiptText.maxVisibleCharacters = 0;
        _targetDropY = _startDropY;

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    private IEnumerator PrintRoutine()
    {
        _isPrinting = true;

        while (_lineQueue.Count > 0)
        {
            string nextLine = _lineQueue.Dequeue();
            bool hasPreviousLines = receiptText.text.Length > 0;
            int startIdx = receiptText.text.Length + (hasPreviousLines ? 1 : 0);

            float prevHeight = receiptText.preferredHeight;
            receiptText.text += (hasPreviousLines ? "\n" : string.Empty) + nextLine;
            receiptText.ForceMeshUpdate();

            float deltaHeight = Mathf.Max(0f, receiptText.preferredHeight - prevHeight);
            if (hasPreviousLines && deltaHeight > 0f)
            {
                _targetDropY = Mathf.Max(maxDropY, _targetDropY - (deltaHeight + extraLineStep));
            }

            int totalChars = receiptText.text.Length;

            for (int i = startIdx; i <= totalChars; i++)
            {
                receiptText.maxVisibleCharacters = i;

                if (i > startIdx && i - 1 < receiptText.text.Length)
                {
                    char currentChar = receiptText.text[i - 1];
                    if (!char.IsWhiteSpace(currentChar) && audioSource != null && tickClip != null)
                    {
                        audioSource.PlayOneShot(tickClip);
                    }
                }

                yield return new WaitForSeconds(charDelay);
            }

            yield return new WaitForSeconds(linePause);
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        _isPrinting = false;
    }

    private void OnDisable()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
        _isPrinting = false;
    }
}