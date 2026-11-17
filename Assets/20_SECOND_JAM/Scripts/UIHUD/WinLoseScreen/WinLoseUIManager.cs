using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    [SerializeField, Required] private DeadAlienFeedback _plorpo;
    [SerializeField, Required] private DeadAlienFeedback _glorgo;
    [SerializeField, Required] private DeadAlienFeedback _blorbo;

    //runtime
    private DeadAlienFeedback _activeAlien;

    protected override void Awake()
    {
        base.Awake();
        InitializeWinLose(AlienName.PLORPO);
    }

    public void InitializeWinLose(AlienName player)
    {
        _activeAlien = player switch
        {
            AlienName.PLORPO => _plorpo,
            AlienName.BLORBO => _blorbo,
            AlienName.GLORGO => _glorgo,
            _ => _activeAlien
        };
    }
    
    public void SetWinScreen()
    {
        Show();
    }

    public void SetLoseScreen()
    {
        _activeAlien.Show();
        Show();
    }

    public enum AlienName
    {
        GLORGO,
        PLORPO,
        BLORBO
    }

}
