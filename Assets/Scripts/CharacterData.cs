using UnityEngine;
using System.Collections.Generic;

public class CharacterData : MonoBehaviour
{
    public static CharacterData Instance;

    //difficulty
    public int difficultyLevel = 1;


    //character 
    public int characterHealth = 100;

    //hotbar
    public ItemData[] slots = new ItemData[6];


    public void SetItem(int slot, ItemData item)
    {
        if (slot >= 0 && slot < slots.Length)
            slots[slot] = item;
    }

    public ItemData GetItem(int slot)
    {
        return (slot >= 0 && slot < slots.Length) ? slots[slot] : null;
    }
    //awake needs to load data from memory when instance is null...
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep this object across scenes
        }
        else
        {
            Destroy(gameObject); // Avoid duplicates
        }
    }
}