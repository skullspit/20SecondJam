using UnityEngine;
using UnityEngine.UI;

namespace dennen
{
    public class AlphaButtons : MonoBehaviour
    {
        [SerializeField] private Image[] _buttons;

        private void Awake()
        {
            foreach (var button in _buttons)
                button.alphaHitTestMinimumThreshold = 0.1f;
        }
    }
}