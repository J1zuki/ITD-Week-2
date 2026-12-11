using UnityEngine;

public class ToggleSwitch : MonoBehaviour
{
    // Object to switch on and off
    public GameObject targetObject;

    public void Toggle()
    {
        targetObject.SetActive(!targetObject.activeSelf);
    }
}