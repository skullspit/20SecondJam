using UnityEngine;

public interface IDirectionSpriteSwappable
{
    DirectionSpriteAnimator DirSpriteAnimator { get; }
    Vector3 LastPos { get; }
    void SetDir();
}
