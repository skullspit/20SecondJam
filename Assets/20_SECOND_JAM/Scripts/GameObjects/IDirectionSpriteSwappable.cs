using UnityEngine;

public interface IDirectionSpriteSwappable
{
    DirectionSpriteSettings DirSpriteSettings { get; }
    Vector3 LastPos { get; }
    void SetDir();
}
