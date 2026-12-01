using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class Duration : EffetBase
{
    [SerializeField] public float tick;
    [SerializeField] public float duration;
    [SerializeField] public bool loop;
    private float temps = 0;
    
    //Hard code. Non. On devrat pouvoir decide de quelle valeur on veut upgradé, modifier..
    public override float Valeur { get => duration; set => duration = value; }

    public override IEnumerator OnRunEffet()
    {
        if (isRunning)
            yield break;
        if (loop)
            temps = 0;
        isRunning = true;

        //implementation actuelle, reduction de l'effet de duration ne fonctionne pas.
        EffetManager.Instance.OnApplyEffet(this.source, this, duration);

        while (temps < duration && temps >= 0)
        {
            yield return RunChild(this.source);
            temps += tick;
            yield return new WaitForSeconds(tick);
        }
        isRunning = false;
    }
}
