using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Stat Effet data base", menuName = "Scriptable Objects/Stat Effet data base")]
public class StatsEffetDataBase : ScriptableObject
{
    public List<StatEffet> stats = new List<StatEffet>();

    [HideInInspector] public int revision;
    [HideInInspector] public int Revision => revision;
    private void OnValidate()
    {
        revision++;
    }
}