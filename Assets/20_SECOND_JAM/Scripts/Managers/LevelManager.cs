using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Transform _startPosition;

    private void Start()
    {
        GameRoomManager.Instance.RegisterCurrentLevelManager(this);
        GameRoomManager.Instance.InitializeGameRoom(_startPosition);
    }
}
