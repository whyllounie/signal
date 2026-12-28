using System.Collections;
using UnityEngine;

public class CheckoutExample : MonoBehaviour
{
    [SerializeField] private ReceiptPrinter printer;

    private IEnumerator Start()
    {
        printer.PrintLine("=== МАГАЗИН ===");
        printer.PrintLine("Кофе x1        180");
        printer.PrintLine("Круассан x2    240");
        printer.PrintLine("----------------");
        printer.PrintLine("ИТОГО:         420");

        yield return new WaitForSeconds(2f);
        printer.PrintLine("СПАСИБО ЗА ПОКУПКУ!");
    }
}