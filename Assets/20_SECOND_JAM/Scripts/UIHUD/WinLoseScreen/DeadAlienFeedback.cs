using MoreMountains.Feedbacks;
using Sirenix.Utilities;
using UnityEngine;

public class DeadAlienFeedback : UIManager<DeadAlienFeedback>
{
    [SerializeField] private MMF_Player[] _playersToInitialize;

    public override void Show(bool immediate = false)
    {
        base.Show(immediate);
        _playersToInitialize.ForEach(i => i.PlayFeedbacks());
    }
}
