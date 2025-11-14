using System.Collections;
using System.Collections.Generic;
using Firebase.Database;
using Newtonsoft.Json;
using UnityEngine;

public class BuildingPersistence : MonoBehaviour
{
    public static BuildingPersistence Instance { get; private set; }

    [Header("Refs")]
    [SerializeField] private Grid grid;
    [SerializeField] private BuildingShopDB buildingDB;
    [SerializeField] private FirebaseDatabaseManager databaseManager;
    [SerializeField] private Transform buildingParent;

    private readonly Dictionary<string, BuildingInstance> _instances = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (!grid) grid = FindObjectOfType<Grid>();
        if (!databaseManager) databaseManager = FindObjectOfType<FirebaseDatabaseManager>();
        if (!buildingDB) buildingDB = Resources.Load<BuildingShopDB>("BuildingShopDB");
    }

    IEnumerator Start()
    {
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);
        yield return LoadBuildingsFromFirebase();
    }

    public void SaveBuilding(BuildingInstance inst)
    {
        if (inst == null || databaseManager == null) return;

        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid)) return;

        var data = inst.ToSaveData();
        if (data == null || string.IsNullOrEmpty(data.definitionId)) return;

        string path = $"Users/{uid}/buildings/{data.instanceId}";
        databaseManager.WriteObject(path, data.ToDictionary());
        _instances[data.instanceId] = inst;
    }

    IEnumerator LoadBuildingsFromFirebase()
    {
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid)) yield break;

        var task = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("buildings")
            .GetValueAsync();

        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Exception != null)
        {
            Debug.LogError("[BuildingPersistence] Load buildings failed: " + task.Exception);
            yield break;
        }

        var snap = task.Result;
        if (snap == null || !snap.Exists) yield break;

        foreach (var child in snap.Children)
        {
            var raw = child.GetRawJsonValue();
            if (string.IsNullOrEmpty(raw)) continue;

            BuildingSaveData data = null;
            try
            {
                data = JsonConvert.DeserializeObject<BuildingSaveData>(raw);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[BuildingPersistence] Deserialize failed: {ex}");
            }

            if (data == null) continue;
            SpawnBuildingFromSave(data);
        }
    }

    void SpawnBuildingFromSave(BuildingSaveData data)
    {
        if (data == null) return;

        var def = FindDefinition(data.definitionId);
        if (def == null)
        {
            Debug.LogWarning($"[BuildingPersistence] Missing BuildingDefinition for id={data.definitionId}");
            return;
        }
        if (!grid)
        {
            Debug.LogError("[BuildingPersistence] Grid reference missing.");
            return;
        }

        var origin = data.Origin;
        var worldPos = grid.GetCellCenterWorld(origin);
        var go = Instantiate(def.prefab, worldPos, Quaternion.identity, buildingParent);

        var anchor = go.GetComponent<BuildingVisualAnchor>();
        if (anchor) anchor.Align(def.sizeInCells, grid.cellSize);

        var inst = go.GetComponent<BuildingInstance>() ?? go.AddComponent<BuildingInstance>();
        inst.InitFromSave(def, data);

        BuildingMapService.I?.MarkOccupied(def.sizeInCells, origin, true);
        _instances[inst.instanceId] = inst;
    }

    BuildingDefinition FindDefinition(string id)
    {
        if (string.IsNullOrEmpty(id) || buildingDB == null || buildingDB.items == null) return null;
        for (int i = 0; i < buildingDB.items.Count; i++)
        {
            var def = buildingDB.items[i];
            if (def != null && def.id == id) return def;
        }
        return null;
    }
}

