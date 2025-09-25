using UnityEngine;
using System.Collections.Generic;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;

    //difficulty
    public int difficultyLevel = 1;

    //generic
    
    public int coins = 0;
    public int deaths = 0;

    //skills
    public int experience = 100;
    public int maxHealth = 100;
    public int strengthSkill = 2;
    public int speedSkill = 2;


    //character -but should save on player
    public int playerHunger = 0;
    public int playerThirst = 0;




    public string playerName = "";



    //inventory
    public Dictionary<int, int> inventory = new Dictionary<int, int>();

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