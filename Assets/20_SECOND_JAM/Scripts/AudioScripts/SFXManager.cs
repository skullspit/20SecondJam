using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class SFXManager : MonoBehaviour
{
    public static void PlaySFX(EventReference fmodEvent)
    {
        RuntimeManager.PlayOneShot(fmodEvent, Vector3.zero);
    }
}
