using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class DeskClock : MonoBehaviour
{
    [SerializeField] float timer;
    public TextMeshPro display;
    private int hour;
    private string minutes;
    private bool nightOver = false;
    public UnityEvent SIXam;
    private void Update()
    {
        timer += Time.deltaTime;
        hour = (int)timer / 60;
        if (hour >= 6)
        {
            if (!nightOver)
            {
                nightOver = true;
                display.text = "06:00";
                SIXam?.Invoke();
            }
            return;
        }

        if ((int)(timer - (hour * 60)) < 10)
            minutes = "0" + (int)(timer - (hour * 60));

        else
            minutes = ((int)(timer - (hour * 60))).ToString();

        display.text = "0" + hour + ":" + minutes;
    }
}
