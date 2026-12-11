using UnityEngine;
using UnityEngine.UI;

// Bouton wa7ed: kaysift ra9mou l Keypad
[RequireComponent(typeof(Button))]
public class KeypadButton : MonoBehaviour
{
    private Keypad keypad;
    private int digit;

    public void Setup(Keypad target, int number)
    {
        keypad = target;
        digit = number;
        GetComponent<Button>().onClick.AddListener(Send);
    }

    private void Send()
    {
        keypad.Press(digit);
    }
}
