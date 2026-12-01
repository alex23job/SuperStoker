using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelInfo : MonoBehaviour
{
    public static List<SimpleLevel> levels = new List<SimpleLevel>();

    public static SimpleLevel GetLevel(int num)
    {
        if (levels.Count == 0)
        {
            GenerateLevels();
        }
        if (num >= 0 && num < levels.Count)
        {
            return levels[num];
        }
        return null;
    }

    private static void GenerateLevels()
    {
        levels.Add(new SimpleLevel(1, 10, 100));
        levels.Add(new SimpleLevel(2, 20, 200));
        levels.Add(new SimpleLevel(3, 30, 400));
        levels.Add(new SimpleLevel(4, 60, 1000));
        levels.Add(new SimpleLevel(5, 120, 2000));
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

[Serializable]
public class SimpleLevel
{
    private int level;
    private int termoTime;
    private int gold;

    public int Level { get { return level; } }
    public int Gold { get { return gold; } }
    public int TermoTime { get { return termoTime; } }

    public SimpleLevel() { }

    public SimpleLevel(int level, int termoTime, int gold)
    {
        this.level = level;
        this.termoTime = termoTime;
        this.gold = gold;
    }
}
