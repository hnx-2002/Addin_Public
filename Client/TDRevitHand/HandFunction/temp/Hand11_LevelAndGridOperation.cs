using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand11_LevelAndGridOperation
    {
        [HandMethod("create_level", "创建标高")]
        public static string CreateLevel(Document doc, string name, double elevation)
        {
            var result = TransactionHelper.Execute(doc, "创建标高", () => {
                // 创建标高
                Level level = Level.Create(doc, elevation);
                level.Name = name;

                return level.Id.ToString();
            });

            return result.Status ? result.ResultValue : string.Empty;
        }

        [HandMethod("create_grid", "创建轴网")]
        public static string CreateGrid(Document doc, double x1, double y1, double z1, double x2, double y2, double z2, string name)
        {
            var result = TransactionHelper.Execute(doc, "创建轴网", () => {
                // 创建线
                XYZ startPoint = new XYZ(x1, y1, z1);
                XYZ endPoint = new XYZ(x2, y2, z2);
                Line line = Line.CreateBound(startPoint, endPoint);

                // 创建轴网
                Grid grid = Grid.Create(doc, line);
                grid.Name = name;

                return grid.Id.ToString();
            });

            return result.Status ? result.ResultValue : string.Empty;
        }

        [HandMethod("modify_level_elevation", "修改标高高度")]
        public static bool ModifyLevelElevation(Document doc, string levelId, double elevation)
        {
            var result = TransactionHelper.Execute(doc, "修改标高高度", () => {
                // 获取标高
                Level level = doc.GetElement(new ElementId(levelId))) as Level;
                if (level != null)
                {
                    // 修改标高高度
                    level.Elevation = elevation;
                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_grid_location", "修改轴网位置")]
        public static bool ModifyGridLocation(Document doc, string gridId, double x1, double y1, double z1, double x2, double y2, double z2)
        {
            var result = TransactionHelper.Execute(doc, "修改轴网位置", () => {
                // 创建线
                XYZ startPoint = new XYZ(x1, y1, z1);
                XYZ endPoint = new XYZ(x2, y2, z2);
                Line newLocation = Line.CreateBound(startPoint, endPoint);

                // 获取轴网
                Grid grid = doc.GetElement(new ElementId(gridId))) as Grid;
                if (grid != null)
                {
                    // 修改轴网位置
                    grid.Curve = newLocation;
                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_level", "删除标高")]
        public static bool DeleteLevel(Document doc, string levelId)
        {
            var result = TransactionHelper.Execute(doc, "删除标高", () => {
                // 删除标高
                bool success = doc.Delete(new ElementId(levelId))).Count > 0;

                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_grid", "删除轴网")]
        public static bool DeleteGrid(Document doc, string gridId)
        {
            var result = TransactionHelper.Execute(doc, "删除轴网", () => {
                // 删除轴网
                bool success = doc.Delete(new ElementId(gridId))).Count > 0;

                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rename_level", "重命名标高")]
        public static bool RenameLevel(Document doc, string levelId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "重命名标高", () => {
                // 获取标高
                Level level = doc.GetElement(new ElementId(levelId))) as Level;
                if (level != null)
                {
                    // 重命名标高
                    level.Name = newName;
                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rename_grid", "重命名轴网")]
        public static bool RenameGrid(Document doc, string gridId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "重命名轴网", () => {
                // 获取轴网
                Grid grid = doc.GetElement(new ElementId(gridId))) as Grid;
                if (grid != null)
                {
                    // 重命名轴网
                    grid.Name = newName;
                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("create_grids_from_lines", "从线创建轴网")]
        public static List<string> CreateGridsFromLines(Document doc, List<List<double>> lines, string namingPattern)
        {
            var result = TransactionHelper.Execute(doc, "从线创建轴网", () => {
                // 创建轴网
                List<string> gridIds = new List<string>();
                for (int i = 0; i < lines.Count; i++)
                {
                    List<double> lineCoords = lines[i];
                    if (lineCoords.Count == 6)
                    {
                        XYZ startPoint = new XYZ(lineCoords[0], lineCoords[1], lineCoords[2]);
                        XYZ endPoint = new XYZ(lineCoords[3], lineCoords[4], lineCoords[5]);
                        Line line = Line.CreateBound(startPoint, endPoint);
                        Grid grid = Grid.Create(doc, line);
                        grid.Name = string.Format(namingPattern, i + 1);
                        gridIds.Add(grid.Id.ToString());
                    }
                }

                return gridIds;
            });

            return result.Status ? result.ResultValue : new List<string>();
        }

        [HandMethod("create_levels_from_elevations", "从高度创建标高")]
        public static List<string> CreateLevelsFromElevations(Document doc, List<double> elevations, string namingPattern)
        {
            var result = TransactionHelper.Execute(doc, "从高度创建标高", () => {
                // 创建标高
                List<string> levelIds = new List<string>();
                for (int i = 0; i < elevations.Count; i++)
                {
                    Level level = Level.Create(doc, elevations[i]);
                    level.Name = string.Format(namingPattern, i + 1);
                    levelIds.Add(level.Id.ToString());
                }

                return levelIds;
            });

            return result.Status ? result.ResultValue : new List<string>();
        }
    }
}