using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Effet Data Table", menuName = "Scriptable Objects/Effet Data Table")]
public class EffetDataTable : ScriptableObject
{
    public List<EffetDataTableRow> row = new List<EffetDataTableRow>();
}

[Serializable]
public class EffetDataTableRow
{
    public StatEffet effet;
    public List<EffetRule> rules = new List<EffetRule>();
}

//Lire dans un format csv et construire à place. Tro confusant dans unity.

public enum EffetRuleOperation
{
    Read,
    Write,
    Add,
    Substract,
    Multiply,
    LowerThan
}
public enum EffetRuleReference//Totallement affreux
{
    R3,
    Source,
    Target
}

[Serializable]
public class EffetRule
{
    public ScriptableObject ope;
    public IOperationEffet Operation => ope as IOperationEffet;
    public EffetRuleReference r1;
    public StatEffet R1;
    public EffetRuleReference r2;
    public StatEffet R2;
}



public interface IJeSuisFloat
{
    public float Valeur { get; set; }
}
public class Register
{
    public IJeSuisFloat R1;
    public IJeSuisFloat R2;
    public IJeSuisFloat R3;
}
public interface IOperationEffet
{
    /// <summary>
    /// Executes an instruction using the supplied registers.
    /// Returns the value to be stored in R3.
    /// </summary>
    /// <param name="r"></param>
    /// <returns></returns>
    public float Operation(Register r);
}

[CreateAssetMenu(fileName = "Operation Effet Affectation", menuName = "Scriptable Objects/Operation Effet/Affectation")]
public class OperationEffetAff : ScriptableObject, IOperationEffet
{
    public float Operation(Register r)
    {
        r.R2.Valeur = r.R1.Valeur;
        return r.R1.Valeur;
    }
}
[CreateAssetMenu(fileName = "Operation Effet Addition", menuName = "Scriptable Objects/Operation Effet/Addition")]
public class OperationEffetAdd : ScriptableObject, IOperationEffet
{
    public float Operation(Register r)
    {
        return r.R1.Valeur + r.R2.Valeur;
    }
}
[CreateAssetMenu(fileName = "Operation Effet Muliply", menuName = "Scriptable Objects/Operation Effet/Muliply")]
public class OperationEffetMuliply : ScriptableObject, IOperationEffet
{
    public float Operation(Register r)
    {
        return r.R1.Valeur * r.R2.Valeur;
    }
}
[CreateAssetMenu(fileName = "Operation Effet Soustraction", menuName = "Scriptable Objects/Operation Effet/Soustraction")]
public class OperationEffetSub : ScriptableObject, IOperationEffet
{
    public float Operation(Register r)
    {
        float r3 = r.R1.Valeur - r.R2.Valeur;
        if (r3 < 0)//Car limitation actuellement sur mon implmentation des operations.
        {
            r3 = 0;
        }
        return r3;
    }
}