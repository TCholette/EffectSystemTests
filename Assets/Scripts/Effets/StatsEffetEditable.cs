using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Stat Effet Editable", menuName = "Scriptable Objects/Stat Effet Editable")]
public class StatsEffetEditable : ScriptableObject
{
    [SerializeField] public StatsEffetDataBase bd;
    public List<StatEffetSer> stats = new List<StatEffetSer>();

    [HideInInspector] public StatsEffetDataBase lastBD;
    [HideInInspector] public int lastRevision = -1;

    private void OnValidate()
    {
        CheckDatabase();
    }
    public void CheckDatabase()
    {
        if (bd == null)
            return;

        // Detect database replacement or modification.
        if (lastBD != bd || lastRevision != bd.Revision)
        {
            Synchronize();
            lastBD = bd;
            lastRevision = bd.Revision;
        }
    }
    private void Synchronize()
    {
        // Remove stats that no longer exist.
        this.stats.RemoveAll(s => s == null || !bd.stats.Contains(s.statScritableObjectReference));

        // Add missing stats.
        foreach (StatEffet stat in bd.stats)
        {
            if (stat == null)
                continue;

            if (!this.stats.Exists(s => s.statScritableObjectReference == stat))
            {
                this.stats.Add(new StatEffetSer(stat));
            }
        }
    }
}
