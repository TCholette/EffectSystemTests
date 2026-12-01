using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;


public class EffetsActif : MonoBehaviour
{
    [SerializeReference] public Dictionary<(EffectType type, EffectType stat), EffetBase> myStat = new();

    Entity myEntity;

    public void ConvertTheListToDict(EffetsConteneur myStatList, Entity myEntity)
    {
        this.myEntity = myEntity;
        foreach (var item in myStatList.effets)
        {
            //if (!myStat.ContainsKey((item.typeEffet, item.statAffecte)))
            //{
            //    myStat.Add((item.typeEffet, item.statAffecte), item);
            //}
        }
    }
    public void OnActivateEffet(EffetsConteneur sourceEffet)
    {
        //foreach (var eff in sourceEffet.effets)
        //{
        //    eff.target = myEntity;
        //    StartCoroutine(eff.OnRunEffet());
        //}
    }

    /// <summary>
    /// Questionnabl en svp..
    /// Ide serait de store le reusltaet de reutilise se resultat..
    /// </summary>
    /// <param name="effetSource"></param>
    public void ApplyEffet(EffetBase effetSource)
    {
        //effetSource.ApplyEffet?.Invoke(effetSource, this, effetSource.typeEffet, effetSource.statAffecte);
        //if (myStat.ContainsKey((effetSource.typeEffet, effetSource.statAffecte)))
        //{
        //    var stat = myStat[(effetSource.typeEffet, effetSource.statAffecte)];
        //    OpResultTempo valRetour = new OpResultTempo();
        //    if (effetSource.Operation != null && effetSource.Operation.GetPersistentEventCount() > 0)
        //    {
        //        Debug.Log("effetSource.Operation PAS egale a null");
        //        effetSource.DoOperation(stat, valRetour);
        //        if (valRetour != null)
        //        {
        //            effetSource.ApplyEffet?.Invoke(valRetour.result, this, effetSource.typeEffet, effetSource.statAffecte);
        //        }
        //        else
        //        {
        //            valRetour = new OpResultTempo();
        //        }
        //    }
        //    if (stat.Operation != null && stat.Operation.GetPersistentEventCount() > 0)
        //    {
        //        Debug.Log("stat.Operation PAS egale a null");
        //        stat.DoOperation(effetSource, valRetour);
        //        if (valRetour != null)
        //        {
        //            effetSource.ApplyEffet?.Invoke(valRetour.result, this, effetSource.typeEffet, effetSource.statAffecte);
        //        }
        //    }
        //}
    }
}
