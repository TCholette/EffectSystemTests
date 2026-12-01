using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class Explosion : EffetBase
{
    [SerializeField] public float radius;
    [SerializeField] public float delayTimeBeforeStart;
    //Courve, qui serait courbe de l'effet. Exemple linaire 100% distance == 0 au centre; 0% quand distance == rayon.
    //Permet avoir courbe custume:)

    //Hard code. Non. On devrat pouvoir decide de quelle valeur on veut upgradé, modifier..
    public override float Valeur { get => radius; set => radius = value; }


    public override IEnumerator OnRunEffet()
    {
        if (isRunning)
            yield break;
        isRunning = true;
        if (delayTimeBeforeStart > 0)
            yield return new WaitForSeconds(delayTimeBeforeStart);
        //logic explosion
        //yield return RunChild(this.source);
        yield return ExplosionLogic();


        isRunning = false;
    }

    //Again, pour le projet, pa d'affaire ici. Trop scpeifique. Je grind le projet.
    //[SerializeField] 
    private IEnumerator ExplosionLogic()
    {
        Vector3 center = source != null ? source.transform.position : Vector3.zero;
        int enemyLayerMask = 1 << 6; // Layer 6 uniquement
        Collider[] hits = Physics.OverlapSphere(center, radius, enemyLayerMask);

        foreach (Collider hit in hits)
        {
            Entity target = hit.GetComponentInParent<Entity>();
            if (target == null)
                continue;
            this.target = target;
            yield return RunChild(this.source);
        }
    }
}
