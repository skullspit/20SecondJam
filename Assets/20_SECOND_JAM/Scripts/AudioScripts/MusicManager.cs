using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    private Coroutine _currentCoro;
    private float _applauseValueSet = 0;
    private float _applauseValueCurrent = 0;

    [SerializeField] private StudioEventEmitter eventEmitter;
    [SerializeField] private SceneField[] levelMusicChangeList;

    private void Start()
    {
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicVolume", 1f);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("ApplauseVolume", 0f);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("SongType", 0);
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

    public void NextLevelMusicChange()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        switch (currentSceneName)
        {
            case "Level_1C":
                //Next level is 2
                SceneMusicChange(2);
                break;
            case "Level_2B":
                //Next level is 3
                SceneMusicChange(3);
                break;
            case "Level_3":
                //Next level is ending CG, main menu music returns
                SceneMusicChange(0);
                break;
            default:
                break;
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
            songvalue = 0;
        }
        else
        {
            songvalue = musicValue;
        }
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicVolume", 0);
        eventEmitter.Stop();
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("SongType", songvalue);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicVolume", 1f);
        eventEmitter.Play();
    }
}
