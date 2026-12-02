using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class SimpleValeur : EffetBase
{
    [SerializeField] public float valeur;
    public override float Valeur { get => valeur; set => valeur = value; }

    public override IEnumerator OnRunEffet()
    {
        if (isRunning)
            yield break;
        isRunning = true;

        //logic effet
        EffetManager.Instance.OnApplyEffet(this.source, this, valeur);

        yield return RunChild(this.source);

        isRunning = false;
    }
}