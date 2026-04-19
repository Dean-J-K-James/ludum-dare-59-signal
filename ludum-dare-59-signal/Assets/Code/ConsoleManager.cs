/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ConsoleManager : Singleton<ConsoleManager>
{
    [SerializeField] private TextMeshProUGUI[] consoleLines;

    private List<string> consoleItems = new List<string>();

    void Start()
    {
        // Hide all lines at start
        foreach (var line in consoleLines)
        {
            if (line != null)
                line.gameObject.SetActive(false);
        }
    }

    public void Log(string message)
    {
        consoleItems.Add(message);
        RefreshConsole();
    }

    private void RefreshConsole()
    {
        foreach (var line in consoleLines)
        {
            if (line != null)
                line.gameObject.SetActive(false);
        }

        if (consoleLines == null || consoleLines.Length == 0)
            return;

        int lines = Mathf.Min(5, consoleLines.Length);
        int consoleCount = consoleItems.Count;

        int startIndex = Mathf.Max(0, consoleCount - lines);

        for (int i = 0; i < lines; i++)
        {
            int messageIndex = startIndex + i;

            if (messageIndex < consoleCount)
            {
                consoleLines[i].text = consoleItems[messageIndex];
                consoleLines[i].gameObject.SetActive(true);
            }
            else
            {
                break;
            }
        }
    }
}