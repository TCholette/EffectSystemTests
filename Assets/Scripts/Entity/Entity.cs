using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    //[SerializeField] private StatsEffetEditable myStat;
    [SerializeField] private List<StatEffet> myStat;
    [SerializeField] protected EffetsConteneur myEffets;
    public EffetsConteneur MyEffets { get => myEffets; }
    void Awake()
    {
        if (myStat != null)
        {
            stats = CoonvertListeToDict(myStat);
        }
    }



    //degeu, devrait alle ailleur
    [HideInInspector] Dictionary<string, StatEf> stats;
    [HideInInspector] public Dictionary<string, StatEf> MyStat { get => stats; }
    [SerializeField] private List<StatEf> myStatDebug;
    private Dictionary<string, StatEf> CoonvertListeToDict(List<StatEffet> myStat)
    {
        Dictionary<string, StatEf> stats = new Dictionary<string, StatEf>();
        myStatDebug = new List<StatEf>(myStat.Count);
        foreach (var item in myStat)
        {
            if (!stats.ContainsKey(item.name))
            {
                var myVar = new StatEf(item);
                myStatDebug.Add(myVar);
                stats.Add(item.name, myVar);
            }
        }
        return stats;
    }
}
