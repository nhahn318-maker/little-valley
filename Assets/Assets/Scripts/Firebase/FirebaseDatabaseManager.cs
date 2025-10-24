using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class FirebaseDatabaseManager : MonoBehaviour {
    private DatabaseReference reference;

    private void Awake()
    {
        FirebaseApp app = FirebaseApp.DefaultInstance;
        reference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    // ❌ Tránh dùng cho JSON: chỉ hợp khi bạn thực sự muốn lưu một chuỗi
    public void WriteDatabase(string path, string message)
    {
        reference.Child(path).SetValueAsync(message).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted) Debug.Log($"[RTDB] Set string OK: {path}");
            else Debug.LogError(task.Exception);
        });
    }

    // ✅ Ghi object: SDK tự serialize thành JSON (khuyên dùng)
    public void WriteObject(string path, object obj)
    {
        reference.Child(path).SetValueAsync(obj).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted) Debug.Log($"[RTDB] Set object OK: {path}");
            else Debug.LogError(task.Exception);
        });
    }

    // ✅ Ghi raw JSON (khi bạn đã SerializeObject trước đó)
    public void WriteRawJson(string path, string rawJson)
    {
        reference.Child(path).SetRawJsonValueAsync(rawJson).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted) Debug.Log($"[RTDB] Set RAW JSON OK: {path}");
            else Debug.LogError(task.Exception);
        });
    }

    // (tuỳ chọn) Đọc theo path bất kỳ
    public void ReadPath(string path)
    {
        reference.Child(path).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (!task.IsCompleted) { Debug.LogError(task.Exception); return; }
            var snap = task.Result;
            Debug.Log(snap.Exists ? $"[RTDB] Read OK {path}: {snap.GetRawJsonValue()}" : $"[RTDB] Not found {path}");
        });
    }

    public void UpdatePaths(Dictionary<string, object> updates)
    {
        reference.UpdateChildrenAsync(updates)
            .ContinueWithOnMainThread(t => {
                if (t.IsCompleted) Debug.Log("[RTDB] UpdateChildren OK");
                else Debug.LogError(t.Exception);
            });
    }
}
