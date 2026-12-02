using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class EffetBase : IJeSuisFloat
{
    [SerializeField] public StatEffet statScritableObjectReference;
    [SerializeReference] public List<EffetBase> enfants = new();


    protected bool isRunning = false;
    public abstract IEnumerator OnRunEffet();

    //Je n'aime pas avoir le target ici. Trouver une methde plus transarante.
    [HideInInspector] public Entity target;
    [HideInInspector] public Entity source;//Source handle est degeu presentement..

    public abstract float Valeur { get; set; }

    protected IEnumerator RunChild(Entity source)
    {
        foreach (var ef in enfants)
        {
            ef.source = source;//Degeu. 
            ef.target = this.target;
            yield return ef.OnRunEffet();
        }
    }
}
