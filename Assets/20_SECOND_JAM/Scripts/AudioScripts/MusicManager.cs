using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class MusicManager : MonoBehaviour
{
    private Coroutine _currentCoro;

    [SerializeField] private StudioEventEmitter eventEmitter;

    private void Awake()
    {
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicVolume", 1f);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("SongType", 1);
    }

    public void SceneMusicChange(int musicValue)
    {
        if (_currentCoro != null)
        {
            StopCoroutine(_currentCoro);
            _currentCoro = null;
        }
        int songvalue;
        if (musicValue < 0 || musicValue > 3)
        {
            songvalue = 1;
        }
        else
        {
            songvalue = musicValue;
        }
        _currentCoro = StartCoroutine(FadeMusicCoro(songvalue));
    }

    private IEnumerator FadeMusicCoro(int upcomingMusic)
    {
        float currentValue = 1f;
        float setValue = 0f;
        while(currentValue != setValue)
        {
            currentValue = Mathf.MoveTowards(currentValue, setValue, 0.05f);
            FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicVolume", currentValue);
            yield return new WaitForSeconds(0.02f);
        }
        eventEmitter.Stop();
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("SongType", upcomingMusic);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicVolume", 1f);
        eventEmitter.Play();
    }
}
