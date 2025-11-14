// BuildingInstance.cs
using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildingInstance : MonoBehaviour {
    public string instanceId;
    public BuildingDefinition def;
    public Vector3Int originCell;      // góc trái-dưới trên grid
    public DateTime placedAt;
    public DateTime finishAt;
    public List<string> animalIds = new();

    public bool IsCompleted => DateTime.UtcNow >= finishAt;

    public void Init(BuildingDefinition d, Vector3Int cell)
    {
        instanceId = Guid.NewGuid().ToString("N");
        def = d;
        originCell = cell;
        placedAt = DateTime.UtcNow;
        finishAt = def.buildSeconds <= 0 ? placedAt : placedAt.AddSeconds(def.buildSeconds);
    }

    public void InitFromSave(BuildingDefinition d, BuildingSaveData data)
    {
        if (data == null) return;

        instanceId = string.IsNullOrEmpty(data.instanceId) ? Guid.NewGuid().ToString("N") : data.instanceId;
        def = d;
        originCell = data.Origin;
        placedAt = data.placedAtTicks != 0 ? new DateTime(data.placedAtTicks, DateTimeKind.Utc) : DateTime.UtcNow;
        finishAt = data.finishAtTicks != 0 ? new DateTime(data.finishAtTicks, DateTimeKind.Utc) : placedAt;

        animalIds = data.animalIds != null ? new List<string>(data.animalIds) : new List<string>();
    }

    public BuildingSaveData ToSaveData() => BuildingSaveData.FromInstance(this);

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (def == null) return;
        Gizmos.color = new Color(0, 1, 0, 0.25f);
        var size = new Vector3(def.sizeInCells.x, def.sizeInCells.y, 1);
        Gizmos.DrawCube(transform.position, size);
    }
#endif
}
