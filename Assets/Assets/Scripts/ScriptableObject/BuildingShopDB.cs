using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Shop/Building DB")]
public class BuildingShopDB : ScriptableObject {
    public List<BuildingDefinition> items = new();
}