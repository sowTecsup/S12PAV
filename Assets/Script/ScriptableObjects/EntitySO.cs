
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EntitySO", menuName = "Scriptable Objects/EntitySO")]
public class EntitySO : ScriptableObject
{
    public string ID;
    public Sprite sprite;
    public int HP;
    public int ManaCost;
    public GameObject Model;
    public List<EntitySO> Database;
}
