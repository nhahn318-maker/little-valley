using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

[System.Serializable]
public class BuildingSaveData
{
    public string instanceId;
    public string definitionId;
    public int originX;
    public int originY;
    public long placedAtTicks;
    public long finishAtTicks;
    public List<string> animalIds = new();

    [JsonIgnore]
    public Vector3Int Origin => new Vector3Int(originX, originY, 0);

    public Dictionary<string, object> ToDictionary()
    {
        return new Dictionary<string, object>
        {
            { "instanceId", instanceId },
            { "definitionId", definitionId },
            { "originX", originX },
            { "originY", originY },
            { "placedAtTicks", placedAtTicks },
            { "finishAtTicks", finishAtTicks },
            { "animalIds", animalIds != null ? new List<string>(animalIds) : new List<string>() }
        };
    }

    public static BuildingSaveData FromInstance(BuildingInstance inst)
    {
        if (inst == null) return null;

        return new BuildingSaveData
        {
            instanceId = inst.instanceId,
            definitionId = inst.def != null ? inst.def.id : "",
            originX = inst.originCell.x,
            originY = inst.originCell.y,
            placedAtTicks = inst.placedAt.Ticks,
            finishAtTicks = inst.finishAt.Ticks,
            animalIds = inst.animalIds != null ? new List<string>(inst.animalIds) : new List<string>()
        };
    }
}

