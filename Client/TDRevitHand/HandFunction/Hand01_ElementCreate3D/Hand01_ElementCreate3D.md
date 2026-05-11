# Hand01_ElementCreate3D 方法使用说明

本文档详细说明 Hand01_ElementCreate3D 类中所有方法的使用方式和 JSON 数据格式。

## 1. 方法列表

| 方法名 | 描述 |
|-------|------|
| CreateWall | 创建墙 |
| CreateFloor | 创建楼板 |
| CreateRoof | 创建屋顶 |
| CreateColumn | 创建柱 |
| CreateBeam | 创建梁 |
| CreateInstanceOnWall | 在墙上创建实例 |
| CreateStair | 创建楼梯 |
| CreateRailings | 创建栏杆 |
| CreateFoundation | 创建基础 |
| CreatePipe | 创建管道 |
| CreateDuct | 创建风管 |
| CreateCableTray | 创建电缆桥架 |
| CreateFitting | 创建管件 |
| CreateFamilyInstance | 创建族实例 |
| CreateGroup | 创建组 |

## 2. 方法详细说明

### 2.1 CreateWall - 创建墙

**功能**：创建墙体元素

**参数**：
- startX, startY, startZ: 起点坐标
- endX, endY, endZ: 终点坐标
- height: 高度
- typeId: 墙类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateWall",
  "params": {
    "startX": 0,
    "startY": 0,
    "startZ": 0,
    "endX": 10,
    "endY": 0,
    "endZ": 0,
    "height": 3,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的墙元素ID

### 2.2 CreateFloor - 创建楼板

**功能**：创建楼板元素

**参数**：
- sketchLines: 轮廓线坐标集合，每个轮廓线由起点和终点的 x,y,z 坐标组成
- typeId: 楼板类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateFloor",
  "params": {
    "sketchLines": [
      [0, 0, 0, 10, 0, 0],
      [10, 0, 0, 10, 10, 0],
      [10, 10, 0, 0, 10, 0],
      [0, 10, 0, 0, 0, 0]
    ],
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的楼板元素ID

### 2.3 CreateRoof - 创建屋顶

**功能**：创建屋顶元素

**参数**：
- sketchLines: 轮廓线坐标集合，每个轮廓线由起点和终点的 x,y,z 坐标组成
- typeId: 屋顶类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateRoof",
  "params": {
    "sketchLines": [
      [0, 0, 3, 10, 0, 3],
      [10, 0, 3, 10, 10, 3],
      [10, 10, 3, 0, 10, 3],
      [0, 10, 3, 0, 0, 3]
    ],
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的屋顶元素ID

### 2.4 CreateColumn - 创建柱

**功能**：创建柱元素

**参数**：
- x, y, z: 位置坐标
- height: 高度
- typeId: 柱类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateColumn",
  "params": {
    "x": 0,
    "y": 0,
    "z": 0,
    "height": 3,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的柱元素ID

### 2.5 CreateBeam - 创建梁

**功能**：创建梁元素

**参数**：
- startX, startY, startZ: 起点坐标
- endX, endY, endZ: 终点坐标
- typeId: 梁类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateBeam",
  "params": {
    "startX": 0,
    "startY": 0,
    "startZ": 3,
    "endX": 10,
    "endY": 0,
    "endZ": 3,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的梁元素ID

### 2.6 CreateInstanceOnWall - 在墙上创建实例

**功能**：在指定墙体上创建实例元素，如门、窗等

**参数**：
- x, y, z: 位置坐标
- typeId: 实例类型ID
- hostWallId: 墙体ID

**JSON 格式**：
```json
{
  "method": "CreateInstanceOnWall",
  "params": {
    "x": 5,
    "y": 0,
    "z": 1.5,
    "typeId": 1,
    "hostWallId": 1
  }
}
```

**返回值**：创建的实例元素ID

### 2.7 CreateStair - 创建楼梯

**功能**：创建楼梯元素

**参数**：
- runLines: 梯段线坐标集合，每个梯段线由起点和终点的 x,y,z 坐标组成
- riserCount: 踢面数量
- riserHeight: 踢面高度
- treadDepth: 踏面深度
- typeId: 楼梯类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateStair",
  "params": {
    "runLines": [[0, 0, 0, 3, 0, 3]],
    "riserCount": 10,
    "riserHeight": 0.3,
    "treadDepth": 0.3,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的楼梯元素ID

### 2.8 CreateRailings - 创建栏杆

**功能**：创建栏杆元素

**参数**：
- startX, startY, startZ: 起点坐标
- endX, endY, endZ: 终点坐标
- typeId: 栏杆类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateRailings",
  "params": {
    "startX": 0,
    "startY": 0,
    "startZ": 3,
    "endX": 10,
    "endY": 0,
    "endZ": 3,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的栏杆元素ID集合

### 2.9 CreateFoundation - 创建基础

**功能**：创建基础元素

**参数**：
- x, y, z: 位置坐标
- typeId: 基础类型ID
- foundationType: 基础类型
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateFoundation",
  "params": {
    "x": 0,
    "y": 0,
    "z": -1,
    "typeId": 1,
    "foundationType": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的基础元素ID

### 2.10 CreatePipe - 创建管道

**功能**：创建管道元素

**参数**：
- startX, startY, startZ: 起点坐标
- endX, endY, endZ: 终点坐标
- diameter: 直径
- typeId: 管道类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreatePipe",
  "params": {
    "startX": 0,
    "startY": 0,
    "startZ": 2,
    "endX": 10,
    "endY": 0,
    "endZ": 2,
    "diameter": 0.1,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的管道元素ID

### 2.11 CreateDuct - 创建风管

**功能**：创建风管元素

**参数**：
- startX, startY, startZ: 起点坐标
- endX, endY, endZ: 终点坐标
- size: 尺寸
- typeId: 风管类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateDuct",
  "params": {
    "startX": 0,
    "startY": 0,
    "startZ": 2.5,
    "endX": 10,
    "endY": 0,
    "endZ": 2.5,
    "size": 0.3,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的风管元素ID

### 2.12 CreateCableTray - 创建电缆桥架

**功能**：创建电缆桥架元素

**参数**：
- startX, startY, startZ: 起点坐标
- endX, endY, endZ: 终点坐标
- width: 宽度
- typeId: 电缆桥架类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateCableTray",
  "params": {
    "startX": 0,
    "startY": 0,
    "startZ": 3,
    "endX": 10,
    "endY": 0,
    "endZ": 3,
    "width": 0.2,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的电缆桥架元素ID

### 2.13 CreateFitting - 创建管件

**功能**：创建管件元素

**参数**：
- x, y, z: 位置坐标
- typeId: 管件类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateFitting",
  "params": {
    "x": 0,
    "y": 0,
    "z": 2,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的管件元素ID

### 2.14 CreateFamilyInstance - 创建族实例

**功能**：创建各种族实例

**参数**：
- x, y, z: 位置坐标
- typeId: 族类型ID
- levelId: 标高ID

**JSON 格式**：
```json
{
  "method": "CreateFamilyInstance",
  "params": {
    "x": 0,
    "y": 0,
    "z": 0,
    "typeId": 1,
    "levelId": 1
  }
}
```

**返回值**：创建的族实例元素ID

### 2.15 CreateGroup - 创建组

**功能**：创建元素组

**参数**：
- elementIds: 元素ID集合
- name: 组名称

**JSON 格式**：
```json
{
  "method": "CreateGroup",
  "params": {
    "elementIds": [1, 2, 3],
    "name": "新组"
  }
}
```

**返回值**：创建的组元素ID

## 3. 执行方法

使用 `ExecuteMethod.Execute` 方法来执行上述方法：

```csharp
string json = "{\"method\":\"CreateWall\",\"params\":{\"startX\":0,\"startY\":0,\"startZ\":0,\"endX\":10,\"endY\":0,\"endZ\":0,\"height\":3,\"typeId\":1,\"levelId\":1}}";
string result = ExecuteMethod.Execute(doc, json);
```

**返回格式**：
```json
{
  "success": true,
  "result": "12345"
}
```

或失败时：
```json
{
  "success": false,
  "message": "错误信息"
}
```

## 4. 注意事项

1. 所有坐标值均为 Revit 内部单位（英尺）
2. 类型ID和标高ID需要根据实际项目中的元素ID进行设置
3. 创建实例时，需要确保指定的墙体ID存在且有效
4. 创建楼梯时，会自动创建顶部标高
5. 部分方法可能需要特定的族类型才能正常工作

## 5. 示例代码

以下是一个完整的示例，展示如何使用 ExecuteMethod 执行 CreateWall 方法：

```csharp
using Autodesk.Revit.DB;
using TDRevitHand;

public void TestCreateWall(Document doc)
{
    // 构建 JSON 请求
    string jsonRequest = @"{
        ""method"": ""CreateWall",
        ""params": {
            ""startX": 0,
            ""startY": 0,
            ""startZ": 0,
            ""endX": 10,
            ""endY": 0,
            ""endZ": 0,
            ""height": 3,
            ""typeId": 1,
            ""levelId": 1
        }
    }";

    // 执行方法
    string result = ExecuteMethod.Execute(doc, jsonRequest);

    // 处理结果
    Console.WriteLine("执行结果: " + result);
}
```
