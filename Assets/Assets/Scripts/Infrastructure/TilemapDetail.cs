using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum TilemapState { Ground, Grass, Soil, WetSoil, Planted }
public enum CropType { None = 0, Beetroot = 1, Cabbage = 2, Tomato = 3, Watermelon = 4, Strawberry = 5, Grapes = 6, Pumpkin = 7, Grain = 8 }

public class TilemapDetail
{
    public int x { get; set; }
    public int y { get; set; }

    public TilemapState tilemapState { get; set; }

    public CropType crop { get; set; } = CropType.None;

    // thời điểm gieo (giây, UTC) -> an toàn khi lưu Firebase
    public long plantedAt { get; set; } = 0;

    // (tuỳ chọn) cờ tưới
    public bool watered { get; set; } = false;

    public int growthStage;

    public float lastGameSecond;

    // Mùa khi trồng crop (để kiểm tra khi đổi mùa)
    public int plantedSeason { get; set; } = -1; // -1 = không xác định

    public TilemapDetail() { }
    public TilemapDetail(int x, int y, TilemapState state)
    {
        this.x = x; this.y = y; this.tilemapState = state;
    }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }


}
