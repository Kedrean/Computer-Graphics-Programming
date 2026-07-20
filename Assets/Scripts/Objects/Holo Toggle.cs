using UnityEngine;
using UnityEngine.InputSystem;

public class HoloToggle : MonoBehaviour
{
    public GameObject hologramPrefab;

    void Update()
    {
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            hologramPrefab.SetActive(!hologramPrefab.activeSelf);
        }
    }
}