using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Effet Conteneur", menuName = "Scriptable Objects/Effet Conteneur")]
public class EffetsConteneurScriptableObj : ScriptableObject
{
    [SerializeReference] public List<EffetBase> effets = new();
}
