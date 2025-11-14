using UnityEngine;

public class WarpSpawnAnchor : MonoBehaviour
{
    [Tooltip("ID dùng trong DoorWarp.targetLocationId để teleport tới điểm này")]
    public string locationId;

    void OnEnable()
    {
        WarpManager.Instance?.RegisterAnchor(this);
    }

    void OnDisable()
    {
        WarpManager.Instance?.UnregisterAnchor(this);
    }
}

