# **Performance Report – Milestone 5**

**Project:** Little Grocery Store  
**Date:** 2026-12-03  
**Branch:** milestone-5

## **1. Testing Environment**

* Device: Xiaomi 15T Pro  
* Platform: Android  
* Build Type: Development Build  
* Scene: Level  
* Tools: Unity Profiler and Unity Memory Profiler  
* Deep Profiling: Disabled  
* Before Build: milestone5_before.apk  
* After Build: milestone5_after.apk

Both versions were tested on the same physical Android device using the same profiling tools and similar gameplay conditions.

## **2. Identified Performance Problem**

The profiling process identified excessive memory consumption by oversized 2D textures.

Several small visual elements, including a navigation button and a grocery product sprite, consumed multiple megabytes of memory.

Excessive texture memory increases memory pressure on mobile devices and may cause loading delays, stuttering, or reduced stability on devices with limited resources. However, no specific player-visible stuttering caused by these textures was confirmed during testing.

## **3. Root Cause**

The main causes identified were:

* Excessive texture resolution relative to the intended display size.  
* Missing Android-specific texture import overrides on inspected assets.  
* Uncompressed RGBA8 texture formats on inspected assets.

The three largest imported textures identified in the original Memory Profiler snapshot were:

| Texture | Allocated Memory |
| --- | --- |
| backbutton | 7.1 MB |
| pixil-frame-0 | 3.8 MB |
| pixil-frame-0 (75) | 3.4 MB |
| **Total** | **14.3 MB** |

## **4. Implemented Fix**

Texture import settings were optimized specifically for Android by reducing maximum texture resolutions and enabling ASTC compression.

| Texture | Max Size | Android Override | Format | Mipmaps |
| --- | --- | --- | --- | --- |
| backbutton | 256 | Enabled | ASTC 4x4 | Disabled |
| pixil-frame-0 | 512 | Enabled | ASTC 4x4 | Disabled |
| pixil-frame-0 (75) | 256 | Enabled | ASTC 4x4 | Disabled |

Compressor Quality was set to Best.

Sprite references were restored where necessary following texture reimport.

The optimization was implemented without changing the gameplay logic.

## **5. Before and After Measurements**

### **Unity Profiler**

| Metric | Before | After | Change |
| --- | --- | --- | --- |
| CPU Frame Time | 32.82 ms | 33.82 ms | +3.0% |
| PlayerLoop GC Alloc | 0 B | 0 B | Unchanged |
| FinishFrameRendering | 31.21 ms | 31.00 ms | -0.7% |
| SetPass Calls | 6 | 6 | Unchanged |
| Triangles | 161 | 161 | Unchanged |
| Vertices | 323 | 323 | Unchanged |
| Texture Memory | 104.3 MB | 90.1 MB | -13.6% |
| Total Used Memory | 326.9 MB | 295.3 MB | -9.7% |

The optimization reduced texture memory by 14.2 MB and total used memory by 31.6 MB in the selected measurements.

Rendering geometry statistics remained unchanged, while frame time remained close to the 30 FPS frame budget.

### **Unity Memory Profiler**

| Metric | Before | After | Reduction |
| --- | --- | --- | --- |
| Texture2D Allocated Memory | 28.6 MB | 14.5 MB | 49.3% |
| Total Resident Memory | 492.9 MB | 456.9 MB | 7.3% |

### **Individual Texture Comparison**

| Texture | Before | After | Reduction |
| --- | --- | --- | --- |
| backbutton | 7.1 MB | 128.5 KB | 98.2% |
| pixil-frame-0 (75) | 3.4 MB | 64.5 KB | 98.1% |
| **Combined** | **10.5 MB** | **192.9 KB** | **98.2%** |

The third texture, pixil-frame-0, was also optimized but was not loaded in the After snapshot. Therefore, it was excluded from the individual texture improvement calculation.

The overall Texture2D memory reduction includes this difference in loaded assets.

## **6. Profiling Evidence**

### **Before Optimization**

![Unity Profiler memory before optimization](Per/Before_memory.png)

### **After Optimization**

![Unity Profiler memory after optimization](Per/After_Memory.png)

## **7. Target Frame Rate**

The application's target frame rate was explicitly set to 30 FPS in the Awake method of Bootstrap.cs.

```
Application.targetFrameRate = 30;
```

A 30 FPS target was selected to balance visual smoothness, rendering workload, battery consumption, and thermal efficiency for a casual mobile management game.

This setting was implemented separately after the texture optimization measurements.

The decision and its rationale are documented in DECISIONS.md.

## **8. Measurement Limitations**

The Before CPU measurement and the Before rendering and memory measurements were collected in separate recordings.

Matching rendering statistics support comparable rendering complexity, but do not establish completely identical gameplay conditions.

The reported frame times represent selected frames rather than averages across the entire recording.

Battery consumption, device temperature, and loading time were not measured.

## **9. Conclusion**

The Android texture optimization successfully reduced the game's measured memory footprint.

The main improvements were:

* Texture Memory reduced by 13.6%.  
* Total Used Memory reduced by 9.7%.  
* Texture2D Allocated Memory reduced by 49.3%.  
* Combined allocated memory of two verified textures reduced by approximately 98.2%.

The results demonstrate improved texture memory efficiency on a real Android device while maintaining comparable rendering complexity.

No improvement in overall frame time was established.
