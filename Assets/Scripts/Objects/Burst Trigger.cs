using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class BurstTrigger : MonoBehaviour
{
    [Header("References")]
    public VisualEffect burst;
    public GameObject artifact;   // The object to destroy

    [Header("Settings")]
    public float destroyDelay = 1.5f;

    private bool hasBursted = false;

    void Update()
    {
        if (hasBursted)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            hasBursted = true;

            burst.Stop();
            burst.SendEvent("OnBurst");

            StartCoroutine(DestroyArtifact());
        }
    }

    IEnumerator DestroyArtifact()
    {
        yield return new WaitForSeconds(destroyDelay);

        if (artifact != null)
        {
            Destroy(artifact);
        }
    }
}