using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FindMusicManager : MonoBehaviour
{
    public void ToggleMusicChange(int value)
    {
        if (FindAnyObjectByType<MusicManager>() == null) return;
        FindAnyObjectByType<MusicManager>().SceneMusicChange(value);
    }
}
