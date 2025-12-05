L# Hướng Dẫn: Sprite Tia Sáng Đè Lên Bóng (Không Che Khuất)

## 📋 TỔNG QUAN

Bạn có 2 sprite:
- **Bóng** (shadow)
- **Tia sáng** (light ray)

Mục tiêu: Tia sáng đè lên bóng nhưng **không che khuất** phần bóng trong tilemap.

---

## 🎯 GIẢI PHÁP

Có 3 cách để làm điều này:

### **Cách 1: Dùng Sorting Order + Alpha Blending (Khuyên dùng)**

#### Bước 1: Tạo 2 Tilemap riêng biệt

1. **Tạo Tilemap cho Bóng**:
   - Trong Hierarchy, tạo GameObject mới: `ShadowTilemap`
   - Thêm component `Tilemap`
   - Thêm component `TilemapRenderer`
   - Đặt sprite bóng vào tilemap này

2. **Tạo Tilemap cho Tia Sáng**:
   - Tạo GameObject mới: `LightRayTilemap`
   - Thêm component `Tilemap`
   - Thêm component `TilemapRenderer`
   - Đặt sprite tia sáng vào tilemap này

#### Bước 2: Setup Sorting Order

1. **Chọn ShadowTilemap**:
   - Trong Inspector, tìm `TilemapRenderer`
   - Set **Sorting Order**: `0` (hoặc số thấp hơn)

2. **Chọn LightRayTilemap**:
   - Trong Inspector, tìm `TilemapRenderer`
   - Set **Sorting Order**: `1` (hoặc số cao hơn bóng)

**Kết quả**: Tia sáng sẽ render sau bóng (đè lên bóng)

#### Bước 3: Điều chỉnh Alpha/Color của Tia Sáng

Để tia sáng không che khuất hoàn toàn bóng, bạn có thể:

**Option A: Giảm Alpha của Sprite Tia Sáng**
1. Chọn sprite tia sáng trong Project
2. Trong Inspector, tìm **Color**
3. Giảm **Alpha** (A) xuống khoảng `150-200` (thay vì 255)
4. Hoặc trong Material của TilemapRenderer, giảm alpha

**Option B: Dùng Material với Additive Blending**
1. Tạo Material mới: `LightRayMaterial`
2. Set Shader: `Sprites/Default` hoặc `Universal Render Pipeline/2D/Sprite-Lit-Default`
3. Trong Material, set **Rendering Mode**: `Transparent`
4. Tùy chỉnh **Color** với alpha thấp hơn
5. Gán material này vào `LightRayTilemap` → `TilemapRenderer` → **Materials**

---

### **Cách 2: Dùng Sorting Layers**

#### Bước 1: Tạo Sorting Layers

1. **Edit → Project Settings → Tags and Layers**
2. Trong **Sorting Layers**, thêm:
   - `Shadow` (Order: 0)
   - `LightRay` (Order: 1)

#### Bước 2: Gán Sorting Layers cho Tilemaps

1. **ShadowTilemap**:
   - `TilemapRenderer` → **Sorting Layer**: `Shadow`
   - **Order in Layer**: `0`

2. **LightRayTilemap**:
   - `TilemapRenderer` → **Sorting Layer**: `LightRay`
   - **Order in Layer**: `0`

**Kết quả**: Tia sáng sẽ luôn render sau bóng

---

### **Cách 3: Dùng Material với Additive Blending (Hiệu ứng sáng nhất)**

#### Bước 1: Tạo Material Additive

1. Tạo Material mới: `LightRayAdditive`
2. Set Shader: `Sprites/Default`
3. Trong Material Inspector:
   - **Rendering Mode**: `Transparent`
   - **Color**: Điều chỉnh alpha (ví dụ: `(1, 1, 1, 0.6)`)

#### Bước 2: Tạo Custom Shader (Nếu cần Additive thật sự)

Nếu muốn hiệu ứng additive (tia sáng làm sáng bóng thay vì che), bạn cần custom shader:

1. Tạo Shader mới: `Assets/Shaders/AdditiveSprite.shader`
2. Copy code shader additive (xem phần Code Examples)
3. Tạo Material dùng shader này
4. Gán vào LightRayTilemap

---

## 📝 VÍ DỤ SETUP HOÀN CHỈNH

### Setup với Sorting Order + Alpha

```
Hierarchy:
├── ShadowTilemap
│   ├── Tilemap
│   └── TilemapRenderer
│       ├── Sorting Order: 0
│       └── Materials: [Default Sprite Material]
│
└── LightRayTilemap
    ├── Tilemap
    └── TilemapRenderer
        ├── Sorting Order: 1  ← Cao hơn bóng
        └── Materials: [LightRayMaterial]  ← Material với alpha thấp
```

### Material LightRayMaterial Settings:

```
Material: LightRayMaterial
├── Shader: Sprites/Default
├── Rendering Mode: Transparent
├── Color: (1, 1, 1, 0.7)  ← Alpha = 0.7 (70% trong suốt)
└── Main Texture: [Sprite Tia Sáng]
```

---

## 🎨 ĐIỀU CHỈNH HIỆU ỨNG

### Làm tia sáng mờ hơn (không che nhiều):

1. **Giảm Alpha**:
   - Material Color Alpha: `0.5` (50% trong suốt)
   - Hoặc Sprite Color Alpha: `128` (50% trong suốt)

2. **Dùng Multiply Blending**:
   - Tạo shader với blend mode: `Blend SrcAlpha OneMinusSrcAlpha`
   - Giảm alpha của sprite

### Làm tia sáng sáng hơn (additive effect):

1. **Dùng Additive Blending**:
   - Shader: `Blend SrcAlpha One` (additive)
   - Tia sáng sẽ làm sáng bóng thay vì che

---

## 🔧 CODE EXAMPLES

### Custom Additive Shader (Nếu cần)

Tạo file: `Assets/Shaders/AdditiveSprite.shader`

```shader
Shader "Custom/AdditiveSprite"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }
    
    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }
        
        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha One  // Additive blending
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnitySprites.cginc"
            
            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityFlipSprite(IN.vertex, _Flip);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }
            
            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(IN.texcoord) * IN.color;
                return c;
            }
            ENDCG
        }
    }
}
```

### Script để điều chỉnh Alpha động (C#)

Tạo script: `Assets/Scripts/LightRayController.cs`

```csharp
using UnityEngine;
using UnityEngine.Tilemaps;

public class LightRayController : MonoBehaviour
{
    [Header("Tilemap References")]
    [SerializeField] private TilemapRenderer lightRayRenderer;
    
    [Header("Alpha Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float alpha = 0.7f;
    
    private Material lightRayMaterial;
    
    void Start()
    {
        if (lightRayRenderer != null && lightRayRenderer.material != null)
        {
            // Tạo material instance để không ảnh hưởng asset gốc
            lightRayMaterial = new Material(lightRayRenderer.material);
            lightRayRenderer.material = lightRayMaterial;
            SetAlpha(alpha);
        }
    }
    
    public void SetAlpha(float newAlpha)
    {
        alpha = Mathf.Clamp01(newAlpha);
        if (lightRayMaterial != null)
        {
            Color color = lightRayMaterial.color;
            color.a = alpha;
            lightRayMaterial.color = color;
        }
    }
    
    void OnValidate()
    {
        if (lightRayMaterial != null)
        {
            SetAlpha(alpha);
        }
    }
}
```

**Cách dùng**:
1. Gán script vào `LightRayTilemap` GameObject
2. Kéo `TilemapRenderer` vào field `Light Ray Renderer`
3. Điều chỉnh `Alpha` trong Inspector (0 = trong suốt, 1 = đục)

---

## ✅ CHECKLIST

### Setup Cơ Bản:
- [ ] Tạo 2 tilemap riêng (Shadow và LightRay)
- [ ] Set Sorting Order: Shadow = 0, LightRay = 1
- [ ] Điều chỉnh alpha của sprite tia sáng
- [ ] Test trong Scene view

### Setup Nâng Cao:
- [ ] Tạo Material riêng cho tia sáng
- [ ] Set Material alpha thấp hơn (0.5-0.7)
- [ ] (Optional) Tạo custom shader additive
- [ ] (Optional) Thêm script điều chỉnh alpha động

---

## 🎯 KẾT QUẢ

Sau khi setup:
- ✅ Tia sáng render **sau** bóng (đè lên)
- ✅ Tia sáng **không che khuất** hoàn toàn bóng
- ✅ Bóng vẫn **nhìn thấy** qua tia sáng
- ✅ Có thể điều chỉnh độ trong suốt dễ dàng

---

## 💡 TIPS

1. **Alpha Values**:
   - `1.0` (255): Đục hoàn toàn (che hết)
   - `0.7` (179): Hơi trong suốt (khuyên dùng)
   - `0.5` (128): Trong suốt 50%
   - `0.3` (77): Rất trong suốt

2. **Sorting Order**:
   - Số càng cao = render càng sau (đè lên)
   - Shadow: 0, LightRay: 1 là đủ

3. **Material Instance**:
   - Luôn tạo Material instance (không dùng trực tiếp asset)
   - Tránh ảnh hưởng đến các tilemap khác

4. **Performance**:
   - Dùng Sorting Order đơn giản hơn Sorting Layers
   - Additive blending tốn performance hơn alpha blending

---

**Chúc bạn thành công!** 🎮✨

