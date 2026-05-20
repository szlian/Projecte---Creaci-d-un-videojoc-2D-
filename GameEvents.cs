using System;
using UnityEngine;

public static class GameEvents
{
    // damage event
    public static Action<int> OnPlayerDamaged;

    // game over event
    public static Action OnGameOver;
}