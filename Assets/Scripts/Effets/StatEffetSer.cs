using System;

[Serializable]
public class StatEffetSer : StatsSuperBase
{
    /// <summary>
    /// DO not touch or modify. FOr script refence only.
    /// </summary>
    public StatEffet statScritableObjectReference;

    /// <summary>
    /// To read in unity inspector (only usage).
    /// </summary>
    public string SkillName_ReadOnly;

    public StatEffetSer(StatEffet stat)
    {
        this.statScritableObjectReference = stat;
        SkillName_ReadOnly = stat != null ? stat.name : string.Empty;
        valeur = stat != null ? stat.valeur : 0f;
    }
}

[Serializable]
public class StatEf : StatsSuperBase
{
    /// <summary>
    /// DO not touch or modify. FOr script refence only.
    /// </summary>
    private StatEffet statScritableObjectReference;
    public string name { get => statScritableObjectReference.name; }

    public StatEf(StatEffetSer stat)
    {
        this.statScritableObjectReference = stat.statScritableObjectReference;
        valeur = stat.valeur;
    }
    public StatEf(StatEffet stat)
    {
        this.statScritableObjectReference = stat;
        valeur = stat.valeur;
    }
}

[Serializable]
public class StatsSuperBase : IJeSuisFloat
{
    public float valeur;
    public float Valeur { get => valeur; set => valeur = value; }
}