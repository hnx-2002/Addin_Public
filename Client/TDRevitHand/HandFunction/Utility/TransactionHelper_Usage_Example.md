# TransactionHelper 使用示例

## 概述

TransactionHelper 是一个用于封装 Revit 事务操作的工具类，它提供了以下功能：

1. 自动处理事务的创建、启动和提交
2. 自动处理异常情况下的事务回滚
3. 提供简洁的委托语法，使代码更加清晰易读

## 使用方法

### 1. 无返回值的方法

```csharp
[HandMethod("example_method", "示例方法")]
public static bool ExampleMethod(Document doc, string parameter)
{
    return TransactionHelper.Execute(doc, "示例方法", () => {
        // 在这里执行需要事务的操作
        // 例如：修改元素属性、创建元素等
        
        return true; // 返回操作是否成功
    });
}
```

### 2. 有返回值的方法

```csharp
[HandMethod("example_method_with_return", "带返回值的示例方法")]
public static string ExampleMethodWithReturn(Document doc, string parameter)
{
    return TransactionHelper.Execute(doc, "带返回值的示例方法", () => {
        // 在这里执行需要事务的操作
        // 例如：创建元素并返回元素ID
        
        // 创建一个示例元素
        Element element = null; // 实际项目中这里会创建真实元素
        
        return element?.Id.ToString(); // 返回元素ID
    });
}
```

## 已修改的文件

以下文件已经修改为使用 TransactionHelper：

1. **Hand01_ElementCreate.cs**
   - CreateWall
   - CreateFloor
   - CreateRoof

2. **Hand02_ElementModify.cs**
   - ModifyElementParameter
   - ModifyElementParameters
   - MoveElement

3. **Hand03_ElementDelete.cs**
   - DeleteElement
   - DeleteElements
   - DeleteElementsByFilter

4. **Hand04_ViewOperation.cs**
   - CreateView
   - DuplicateView

5. **Hand08_MaterialOperation.cs**
   - CreateMaterial

## 未修改的文件

以下文件需要按照上述示例修改为使用 TransactionHelper：

1. Hand05_ModelOperation.cs
2. Hand06_SelectionOperation.cs
3. Hand07_GeometryOperation.cs
4. Hand09_FamilyOperation.cs
5. Hand10_ScheduleOperation.cs
6. Hand11_LevelAndGridOperation.cs
7. Hand12_PhaseOperation.cs
8. Hand13_SharedParameterOperation.cs
9. Hand14_ProjectSettingsOperation.cs
10. Hand15_WorksetAndCollaborationOperation.cs
11. Hand16_GroupOperation.cs
12. Hand17_ImportLinkOperation.cs
13. Hand18_AnnotationTagOperation.cs
14. Hand19_DimensionOperation.cs
15. Hand20_PrintExportOperation.cs

## 修改步骤

1. 导入 TransactionHelper 命名空间（如果尚未导入）
2. 将方法体替换为使用 TransactionHelper.Execute 的形式
3. 将原来在事务中的代码移到 lambda 表达式中
4. 移除原来的 using (Transaction trans = ...) 代码块
5. 确保方法返回值与 TransactionHelper.Execute 的返回值匹配

## 注意事项

1. 对于需要 UIDocument 的方法（如选择操作），仍然需要传递 UIDocument 参数
2. 对于不需要事务的操作（如只读操作），不需要使用 TransactionHelper
3. 确保在 lambda 表达式中正确处理异常情况
4. 对于复杂的事务操作，可以将逻辑提取到单独的方法中，然后在 lambda 表达式中调用该方法

## 示例：修改 Hand05_ModelOperation.cs 中的方法

```csharp
// 修改前
[HandMethod("save_model", "保存模型")]
public static bool SaveModel(Document doc)
{
    using (Transaction trans = new Transaction(doc, "保存模型"))
    {
        trans.Start();
        doc.Save();
        trans.Commit();
        return true;
    }
}

// 修改后
[HandMethod("save_model", "保存模型")]
public static bool SaveModel(Document doc)
{
    return TransactionHelper.Execute(doc, "保存模型", () => {
        doc.Save();
        return true;
    });
}
```

## 总结

使用 TransactionHelper 可以使代码更加简洁、清晰，并且能够确保事务的正确处理，包括异常情况下的回滚。请按照上述示例，将所有 Hand 方法类中的事务操作修改为使用 TransactionHelper。