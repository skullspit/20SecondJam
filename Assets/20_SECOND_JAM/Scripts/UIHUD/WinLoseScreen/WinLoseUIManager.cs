using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    [SerializeField, Required] private TextMeshProUGUI _winLoseText;
    
    public void SetWinScreen()
    {
        _winLoseText.text = "You Win!";
        Show();
    }

    public void SetLoseScreen()
    {
        _winLoseText.text = "You Lose!";
        Show();
    }

}
