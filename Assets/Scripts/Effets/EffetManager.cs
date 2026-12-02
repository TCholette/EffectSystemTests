using System;
using System.Collections.Generic;
using UnityEngine;

public class EffetManager : MonoBehaviour
{
    [SerializeField] EffetDataTable db;
    private Dictionary<string, EffetDataTableRow> dbDict;
    private static EffetManager instance;
    [HideInInspector] public static EffetManager Instance {  get { return instance; } }

    Register r;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        r = new Register();
        r.R3 = new StatsSuperBase();

        dbDict = new Dictionary<string, EffetDataTableRow>();
        foreach (var item in db.row)
        {
            if (!dbDict.ContainsKey(item.effet.name))
            {
                dbDict.Add(item.effet.name, item);
            }
        }
    }
    public void OnActivateEffet(Entity source, Entity target)
    {
        foreach (var eff in source.MyEffets.effets)
        {
            eff.source = source;//Degeu..
            eff.target = target;
            StartCoroutine(eff.OnRunEffet());
        }
    }

    public void OnApplyEffet(Entity source, EffetBase effet, float valu)
    {
        if (effet.statScritableObjectReference == null)
        {
            return;
        }
        if (!dbDict.ContainsKey(effet.statScritableObjectReference.name))
        {
            return;
        }
        var rules = dbDict[effet.statScritableObjectReference.name].rules;

        r.R1 = null;
        r.R2 = null;
        r.R3.Valeur = 0;

        // i think i need to do a new. Becsue if r.R3 still have a old reference.. does putting null will call the garbage?
        foreach (var rule in rules)
        {
            r.R1 = null;
            r.R2 = null;
            if (rule.r1 == EffetRuleReference.Source)
            {
                r.R1 = effet;
            }
            else if (rule.r1 == EffetRuleReference.Target)
            {
                if (effet.target.MyStat.ContainsKey(rule.R1.name))
                {
                    r.R1 = effet.target.MyStat[rule.R1.name];
                }
                else
                {
                    Debug.LogWarning($"Key {rule.R1.name} not found. returning without running rules..");
                }
            }
            else //(rule.r1 == EffetRuleReference.R3)
            {
                r.R1 = r.R3;
            }

            if (rule.r2 == EffetRuleReference.Source)
            {
                r.R2 = effet;
            }
            else if (rule.r2 == EffetRuleReference.Target)
            {
                if (effet.target.MyStat.ContainsKey(rule.R2.name))
                {
                    r.R2 = effet.target.MyStat[rule.R2.name];
                    //Debug.Log(r.R2.Valeur.ToString("F4") + " IN");
                }
                else
                {
                    Debug.LogWarning($"Key {rule.R2.name} not found. returning without running rules..");
                }
            }
            else //(rule.r1 == EffetRuleReference.R3)
            {
                r.R2 = r.R3;
            }
            //Debug.Log($"R1.Valeur = {r.R1.Valeur} | R2.Valeur = {r.R2.Valeur} | R3.Valeur = {r.R3.Valeur}");
            r.R3.Valeur = rule.Operation.Operation(r);
            //Debug.Log($"Operation: {rule.Operation.GetType()}  |  R3.Valeur = {r.R3.Valeur}");
        }
    }
}

