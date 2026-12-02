using System.Collections.Generic;
using UnityEngine;

public class EffetsConteneur : MonoBehaviour
{
    [SerializeField] EffetsConteneurScriptableObj myEffet;
    [SerializeReference] public List<EffetBase> effets;

    private void Awake()
    {
        OnResetStat();
    }
    public void OnResetStat()
    {
        if (myEffet == null)
            return;
        effets = new List<EffetBase>();
        //Je pense que effetBase n'est pas scritableobject, potentiellement probleme entre le build et editr.
        foreach (var item in myEffet.effets)
        {
            var nouvEffet = NewEffet(item);
            effets.Add(nouvEffet);
        }
    }
    /// <summary>
    /// Meilleur maniere de faire cela..
    /// </summary>
    /// <param name="itemToCopy"></param>
    /// <returns></returns>
    private EffetBase NewEffet(EffetBase itemToCopy)
    {
        if (itemToCopy is SimpleValeur s)
        {
            var e = new SimpleValeur()
            {
                statScritableObjectReference = s.statScritableObjectReference,
                target = null,
                source = null,
                enfants = OnResetStatRecursive(itemToCopy),
                valeur = s.valeur,
            };
            return e;
        }
        else if (itemToCopy is Explosion expl)
        {
            var e = new Explosion()
            {
                statScritableObjectReference = expl.statScritableObjectReference,
                target = null,
                source = null,
                enfants = OnResetStatRecursive(itemToCopy),
                delayTimeBeforeStart = expl.delayTimeBeforeStart,
                radius = expl.radius
            };
            return e;
        }
        else if (itemToCopy is Duration dur)
        {
            var e = new Duration()
            {
                statScritableObjectReference = dur.statScritableObjectReference,
                target = null,
                source = null,
                enfants = OnResetStatRecursive(itemToCopy),
                duration = dur.duration,
                tick = dur.tick,
                loop = dur.loop
            };
            return e;
        }
        return null;
    }
    private List<EffetBase> OnResetStatRecursive(EffetBase parent)
    {
        List<EffetBase> enfant = new List<EffetBase>();
        foreach (var item in parent.enfants)
        {
            var nouvItem = NewEffet(item);
            if (nouvItem != null)
                enfant.Add(nouvItem);
        }
        return enfant;
    }
}
