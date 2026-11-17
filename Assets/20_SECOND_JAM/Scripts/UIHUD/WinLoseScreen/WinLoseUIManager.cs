using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    // [SerializeField, Required] private TextMeshProUGUI _winLoseText;
    
    public void SetWinScreen()
    {
        Show();
    }

    public void SetLoseScreen()
    {
        Show();
    }

}
