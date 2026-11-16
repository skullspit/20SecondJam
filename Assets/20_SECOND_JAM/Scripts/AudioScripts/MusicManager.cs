using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class MusicManager : MonoBehaviour
{
    private Coroutine _currentCoro;
    private float _applauseValueSet = 0;
    private float _applauseValueCurrent = 0;

    [SerializeField] private StudioEventEmitter eventEmitter;

    private void Awake()
    {
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicVolume", 1f);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("ApplauseVolume", 0f);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("SongType", 1);
    }

    private void Update()
    {
        if (_applauseValueSet != _applauseValueCurrent)
        {
            float nextCurrentValue = Mathf.MoveTowards(_applauseValueCurrent, _applauseValueSet, 0.05f);
            FMODUnity.RuntimeManager.StudioSystem.setParameterByName("ApplauseVolume", nextCurrentValue);
            _applauseValueCurrent = nextCurrentValue;
        }
    }

    public void ToggleApplause(bool value)
    {
        if (value)
        {
            _applauseValueSet = 1f;
        }
        else
        {
            _applauseValueSet = 0;
        }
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
