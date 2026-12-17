using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int Keys { get; private set; }
    public event Action<int> OnKeysChanged;

    public void AddKey() { Keys++; OnKeysChanged?.Invoke(Keys); }

    public bool TrySpend(int n)
    {
        if (Keys < n) return false;
        Keys -= n;
        OnKeysChanged?.Invoke(Keys);
        return true;
    }
}