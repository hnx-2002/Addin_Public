using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Electrical;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand01_ElementCreate3D
    {
        [HandMethod("CreateWall", "创建墙",
            "参数：doc(文档)," +
            " startX,startY,startZ(起点坐标)," +
            " endX,endY,endZ(终点坐标)," +
            " height(高度)," +
            " typeId(墙类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建墙体元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateWall\"," +
            "\"params\":{" +
            "\"startX\":0,\"startY\":0,\"startZ\":0," +
            "\"endX\":10,\"endY\":0,\"endZ\":0," +
            "\"height\":3,\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateWall(Document doc,
            double startX, double startY, double startZ,
            double endX, double endY, double endZ,
            double height, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建墙", () =>
            {
                // 获取墙类型和标高
                WallType wallType = doc.GetElement(new ElementId(typeId)) as WallType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建点和线
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);
                Line line = Line.CreateBound(startPoint, endPoint);

                // 创建墙
                Wall wall = Wall.Create(doc, line, wallType.Id, level.Id, height, 0, false, false);

                return wall.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateFloor", "创建楼板",
            "参数：doc(文档)," +
            " sketchLines(轮廓线坐标集合)," +
            " typeId(楼板类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建楼板元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateFloor\"," +
            "\"params\":{" +
            "\"sketchLines\":[[0,0,0,10,0,0],[10,0,0,10,10,0],[10,10,0,0,10,0],[0,10,0,0,0,0]]," +
            "\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateFloor(Document doc,
            List<List<double>> sketchLines, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建楼板", () =>
            {
                // 获取楼板类型和标高
                FloorType floorType = doc.GetElement(new ElementId(typeId)) as FloorType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建楼板轮廓
                CurveArray curveArray = new CurveArray();
                foreach (List<double> lineCoords in sketchLines)
                {
                    if (lineCoords.Count == 6)
                    {
                        XYZ startPoint = new XYZ(lineCoords[0], lineCoords[1], lineCoords[2]);
                        XYZ endPoint = new XYZ(lineCoords[3], lineCoords[4], lineCoords[5]);
                        Line line = Line.CreateBound(startPoint, endPoint);
                        curveArray.Append(line);
                    }
                }

                // 创建楼板
                Floor floor = doc.Create.NewFloor(curveArray, floorType, level, false);

                return floor.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateRoof", "创建屋顶",
            "参数：doc(文档)," +
            " sketchLines(轮廓线坐标集合)," +
            " typeId(屋顶类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建屋顶元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateRoof\"," +
            "\"params\":{" +
            "\"sketchLines\":[[0,0,3,10,0,3],[10,0,3,10,10,3],[10,10,3,0,10,3],[0,10,3,0,0,3]]," +
            "\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateRoof(Document doc,
            List<List<double>> sketchLines, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建屋顶", () =>
            {
                // 获取屋顶类型和标高
                RoofType roofType = doc.GetElement(new ElementId(typeId)) as RoofType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建屋顶轮廓
                CurveArray curveArray = new CurveArray();
                foreach (List<double> lineCoords in sketchLines)
                {
                    if (lineCoords.Count == 6)
                    {
                        XYZ startPoint = new XYZ(lineCoords[0], lineCoords[1], lineCoords[2]);
                        XYZ endPoint = new XYZ(lineCoords[3], lineCoords[4], lineCoords[5]);
                        Line line = Line.CreateBound(startPoint, endPoint);
                        curveArray.Append(line);
                    }
                }

                // 创建屋顶
                ModelCurveArray modelCurveArray = new ModelCurveArray();
                FootPrintRoof roof = doc.Create.NewFootPrintRoof(curveArray, level, roofType, out modelCurveArray);

                return roof.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateColumn", "创建柱",
            "参数：doc(文档)," +
            " x,y,z(位置坐标)," +
            " height(高度)," +
            " typeId(柱类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建柱元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateColumn\"," +
            "\"params\":{" +
            "\"x\":0,\"y\":0,\"z\":0," +
            "\"height\":3,\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateColumn(Document doc,
            double x, double y, double z,
            double height, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建柱", () =>
            {
                // 获取柱类型和标高
                FamilySymbol columnType = doc.GetElement(new ElementId(typeId)) as FamilySymbol;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建点
                XYZ location = new XYZ(x, y, z);

                // 创建柱
                FamilyInstance column = doc.Create.NewFamilyInstance(location, columnType, level, StructuralType.Column);

                // 设置柱高度
                Parameter heightParam = column.get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM);
                if (heightParam != null)
                {
                    heightParam.Set(height);
                }

                return column.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateBeam", "创建梁",
            "参数：doc(文档)," +
            " startX,startY,startZ(起点坐标)," +
            " endX,endY,endZ(终点坐标)," +
            " typeId(梁类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建梁元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateBeam\"," +
            "\"params\":{" +
            "\"startX\":0,\"startY\":0,\"startZ\":3," +
            "\"endX\":10,\"endY\":0,\"endZ\":3," +
            "\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateBeam(Document doc,
            double startX, double startY, double startZ,
            double endX, double endY, double endZ,
            int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建梁", () =>
            {
                // 获取梁类型和标高
                FamilySymbol beamType = doc.GetElement(new ElementId(typeId)) as FamilySymbol;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建点和线
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);
                Line line = Line.CreateBound(startPoint, endPoint);

                // 创建梁
                FamilyInstance beam = doc.Create.NewFamilyInstance(
                    line, beamType, level, StructuralType.Beam);

                return beam.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateInstanceOnWall", "在墙上创建实例",
            "参数：doc(文档)," +
            " x,y,z(位置坐标)," +
            " typeId(实例类型ID)," +
            " hostWallId(墙体ID)；" +
            "用途：在指定墙体上创建实例元素，如门、窗等；" +
            "JSON格式：{" +
            "\"method\":\"CreateInstanceOnWall\"," +
            "\"params\":{" +
            "\"x\":5,\"y\":0,\"z\":1.5," +
            "\"typeId\":1,\"hostWallId\":1" +
            "}" +
            "}"
        )]
        public static string CreateInstanceOnWall(Document doc,
            double x, double y, double z,
            int typeId, int hostWallId)
        {
            var result = TransactionHelper.Execute(doc, "在墙上创建实例", () =>
            {
                // 获取墙体、实例类型
                Wall hostWall = doc.GetElement(new ElementId(hostWallId)) as Wall;
                FamilySymbol familySymbol = doc.GetElement(new ElementId(typeId)) as FamilySymbol;
                Level level = doc.GetElement(hostWall.LevelId) as Level;

                // 创建点
                XYZ location = new XYZ(x, y, z);

                // 创建实例
                FamilyInstance instance = doc.Create.NewFamilyInstance(location,
                    familySymbol, hostWall, level, StructuralType.NonStructural);

                return instance.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        //[HandMethod("create_room", "创建房间")]
        //public static string CreateRoom(Document doc,
        //    List<List<double>> boundaryLines, int levelId)
        //{
        //    var result = TransactionHelper.Execute(doc, "创建房间", () =>
        //    {
        //        // 获取标高
        //        Level level = doc.GetElement(new ElementId(levelId)) as Level;

        //        // 创建房间
        //        // 注意：实际创建房间需要在封闭区域内，这里简化处理
        //        Room room = doc.Create.NewRoom(level, "新房间");

        //        return room.Id.ToString();
        //    });

        //    return result.Status ? result.ResultValue : null;
        //}

        //[HandMethod("create_space", "创建空间")]
        //public static string CreateSpace(Document doc,
        //    List<List<double>> boundaryLines, int levelId)
        //{
        //    var result = TransactionHelper.Execute(doc, "创建空间", () =>
        //    {
        //        // 获取标高
        //        Level level = doc.GetElement(new ElementId(levelId)) as Level;

        //        // 创建空间
        //        // 注意：实际创建空间需要在封闭区域内，这里简化处理
        //        Space space = doc.Create.NewSpace(level, "新空间");

        //        return space.Id.ToString();
        //    });

        //    return result.Status ? result.ResultValue : null;
        //}


        [HandMethod("CreateStair", "创建楼梯",
            "参数：doc(文档)," +
            " runLines(梯段线坐标集合)," +
            " riserCount(踢面数量)," +
            " riserHeight(踢面高度)," +
            " treadDepth(踏面深度)," +
            " typeId(楼梯类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建楼梯元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateStair\"," +
            "\"params\":{" +
            "\"runLines\":[[0,0,0,3,0,3]]," +
            "\"riserCount\":10,\"riserHeight\":0.3,\"treadDepth\":0.3," +
            "\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateStair(Document doc, List<List<double>> runLines,
            int riserCount, double riserHeight, double treadDepth, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建楼梯", () =>
            {
                // 获取楼梯类型和标高
                StairsType stairType = doc.GetElement(new ElementId(typeId)) as StairsType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 根据踢面数量和踢面高度计算楼梯高度
                double stairHeight = riserCount * riserHeight;

                // 创建顶部标高
                Level topLevel = Level.Create(doc, level.Elevation + stairHeight);

                // 创建楼梯
                ElementId stairsId = null;
                using (StairsEditScope stairsScope = new StairsEditScope(doc, "New Stairs"))
                {
                    stairsId = stairsScope.Start(level.Id, topLevel.Id);

                    // 创建楼梯梯段
                    // 使用输入的runLines参数来创建梯段
                    if (runLines != null && runLines.Count > 0)
                    {
                        // 从runLines中获取第一个梯段的起点和终点
                        List<double> firstRun = runLines[0];
                        if (firstRun.Count >= 6)
                        {
                            // 使用输入的坐标创建梯段
                            XYZ startPoint = new XYZ(firstRun[0], firstRun[1], level.Elevation);
                            XYZ endPoint = new XYZ(firstRun[3], firstRun[4], topLevel.Elevation);
                            Line runLine = Line.CreateBound(startPoint, endPoint);
                            StairsRun stairsRun = StairsRun.CreateStraightRun(doc, stairsId, runLine, StairsRunJustification.Center);
                            stairsRun.ActualRunWidth = 1.2;
                        }
                    }
                    else
                    {
                        // 如果没有输入runLines，创建一个默认梯段
                        // 根据踏面深度和踢面数量计算梯段长度
                        double runLength = riserCount * treadDepth;
                        XYZ startPoint = new XYZ(0, 0, level.Elevation);
                        XYZ endPoint = new XYZ(runLength, 0, topLevel.Elevation);
                        Line runLine = Line.CreateBound(startPoint, endPoint);
                        StairsRun stairsRun = StairsRun.CreateStraightRun(doc, stairsId, runLine, StairsRunJustification.Center);
                        stairsRun.ActualRunWidth = 1.2;
                    }

                    stairsScope.Commit(new GenericFailurePreprocessor());
                }

                return stairsId.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateRailings", "创建栏杆",
            "参数：doc(文档)," +
            " startX,startY,startZ(起点坐标)," +
            " endX,endY,endZ(终点坐标)," +
            " typeId(栏杆类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建栏杆元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateRailings\"," +
            "\"params\":{" +
            "\"startX\":0,\"startY\":0,\"startZ\":3," +
            "\"endX\":10,\"endY\":0,\"endZ\":3," +
            "\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateRailings(Document doc,
            double startX, double startY, double startZ,
            double endX, double endY, double endZ,
            int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建栏杆", () =>
            {
                // 获取栏杆类型和标高
                RailingType railingType = doc.GetElement(new ElementId(typeId)) as RailingType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建点和线
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);
                Line line = Line.CreateBound(startPoint, endPoint);

                // 创建模型线作为路径
                ModelCurve path = doc.Create.NewModelCurve(line,
                    SketchPlane.Create(doc, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, startPoint)));

                // 创建栏杆
                ISet<ElementId> railingIds = Railing.Create(doc, path.Id,
                    railingType.Id, level.Id, RailingPlacementPosition.Undefined);

                var res = JsonConvert.SerializeObject(railingIds);
                return res;
            });

            return result.Status ? result.ResultValue : null;
        }


        [HandMethod("CreateFoundation", "创建基础",
            "参数：doc(文档)," +
            " x,y,z(位置坐标)," +
            " typeId(基础类型ID)," +
            " foundationType(基础类型)," +
            " levelId(标高ID)；" +
            "用途：创建基础元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateFoundation\"," +
            "\"params\":{" +
            "\"x\":0,\"y\":0,\"z\":-1," +
            "\"typeId\":1,\"foundationType\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateFoundation(Document doc,
            double x, double y, double z,
            int typeId, int foundationType, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建基础", () =>
            {
                // 获取基础类型和标高
                FamilySymbol foundationTypeSymbol = doc.GetElement(new ElementId(typeId)) as FamilySymbol;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建点
                XYZ location = new XYZ(x, y, z);

                // 创建基础
                FamilyInstance foundation = doc.Create.NewFamilyInstance(location, foundationTypeSymbol, level, StructuralType.Footing);

                return foundation.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreatePipe", "创建管道",
            "参数：doc(文档)," +
            " startX,startY,startZ(起点坐标)," +
            " endX,endY,endZ(终点坐标)," +
            " diameter(直径)," +
            " typeId(管道类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建管道元素；" +
            "JSON格式：{" +
            "\"method\":\"CreatePipe\"," +
            "\"params\":{" +
            "\"startX\":0,\"startY\":0,\"startZ\":2," +
            "\"endX\":10,\"endY\":0,\"endZ\":2," +
            "\"diameter\":0.1,\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreatePipe(Document doc,
            double startX, double startY, double startZ,
            double endX, double endY, double endZ,
            double diameter, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建管道", () =>
            {
                // 获取管道类型和标高
                PipeType pipeType = doc.GetElement(new ElementId(typeId)) as PipeType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 获取系统类型
                MechanicalSystemType systemType = new FilteredElementCollector(doc)
                    .OfClass(typeof(MechanicalSystemType)).FirstElement() as MechanicalSystemType;

                // 创建点
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);

                // 创建管道
                Pipe pipe = Pipe.Create(doc, systemType.Id, pipeType.Id, level.Id, startPoint, endPoint);

                // 设置直径
                Parameter diameterParam = pipe.get_Parameter(BuiltInParameter.RBS_PIPE_DIAMETER_PARAM);
                if (diameterParam != null)
                {
                    diameterParam.Set(diameter);
                }

                return pipe.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateDuct", "创建风管",
            "参数：doc(文档)," +
            " startX,startY,startZ(起点坐标)," +
            " endX,endY,endZ(终点坐标)," +
            " size(尺寸)," +
            " typeId(风管类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建风管元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateDuct\"," +
            "\"params\":{" +
            "\"startX\":0,\"startY\":0,\"startZ\":2.5," +
            "\"endX\":10,\"endY\":0,\"endZ\":2.5," +
            "\"size\":0.3,\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateDuct(Document doc,
            double startX, double startY, double startZ,
            double endX, double endY, double endZ,
            double size, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建风管", () =>
            {
                // 获取风管类型和标高
                DuctType ductType = doc.GetElement(new ElementId(typeId)) as DuctType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 获取系统类型
                MechanicalSystemType systemType = new FilteredElementCollector(doc)
                    .OfClass(typeof(MechanicalSystemType)).FirstElement() as MechanicalSystemType;

                // 创建点
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);

                // 创建风管
                Duct duct = Duct.Create(doc, systemType.Id, ductType.Id, level.Id, startPoint, endPoint);

                // 设置尺寸
                Parameter sizeParam = duct.get_Parameter(BuiltInParameter.RBS_CURVE_DIAMETER_PARAM);
                if (sizeParam != null)
                {
                    sizeParam.Set(size);
                }

                return duct.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateCableTray", "创建电缆桥架",
            "参数：doc(文档)," +
            " startX,startY,startZ(起点坐标)," +
            " endX,endY,endZ(终点坐标)," +
            " width(宽度)," +
            " typeId(电缆桥架类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建电缆桥架元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateCableTray\"," +
            "\"params\":{" +
            "\"startX\":0,\"startY\":0,\"startZ\":3," +
            "\"endX\":10,\"endY\":0,\"endZ\":3," +
            "\"width\":0.2,\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateCableTray(Document doc,
            double startX, double startY, double startZ,
            double endX, double endY, double endZ,
            double width, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建电缆桥架", () =>
            {
                // 获取电缆桥架类型和标高
                CableTrayType cableTrayType = doc.GetElement(new ElementId(typeId)) as CableTrayType;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建点
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);

                // 创建电缆桥架
                CableTray cableTray = CableTray.Create(doc, cableTrayType.Id, startPoint, endPoint, level.Id);

                // 设置宽度
                Parameter widthParam = cableTray.get_Parameter(BuiltInParameter.RBS_CABLETRAY_WIDTH_PARAM);
                if (widthParam != null)
                {
                    widthParam.Set(width);
                }

                return cableTray.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateFitting", "创建管件",
            "参数：doc(文档)," +
            " x,y,z(位置坐标)," +
            " typeId(管件类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建管件元素；" +
            "JSON格式：{" +
            "\"method\":\"CreateFitting\"," +
            "\"params\":{" +
            "\"x\":0,\"y\":0,\"z\":2," +
            "\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateFitting(Document doc,
            double x, double y, double z,
            int typeId, int levelId)
        {
            //TODO，以下内容是创建管件，可以直接调用CreateFamilyInstance方法
            //var result = TransactionHelper.Execute(doc, "创建管件", () =>
            //{
            //    // 获取管件类型和标高
            //    FamilySymbol fittingType = doc.GetElement(new ElementId(typeId)) as FamilySymbol;
            //    Level level = doc.GetElement(new ElementId(levelId)) as Level;

            //    // 创建点
            //    XYZ location = new XYZ(x, y, z);

            //    // 创建管件
            //    FamilyInstance fitting = doc.Create.NewFamilyInstance(location,
            //        fittingType, level, StructuralType.NonStructural);

            //    return fitting.Id.ToString();
            //});

            var newInstanceIdStr = CreateFamilyInstance(doc, x, y, z, typeId, levelId);

            //TODO 这里应该加上新创建的管件跟已存在的管道之间进行连接的操作。已存在的管道应该作为入参

            return newInstanceIdStr;
        }

        [HandMethod("CreateFamilyInstance", "创建族实例",
            "参数：doc(文档)," +
            " x,y,z(位置坐标)," +
            " typeId(族类型ID)," +
            " levelId(标高ID)；" +
            "用途：创建各种族实例；" +
            "JSON格式：{" +
            "\"method\":\"CreateFamilyInstance\"," +
            "\"params\":{" +
            "\"x\":0,\"y\":0,\"z\":0," +
            "\"typeId\":1,\"levelId\":1" +
            "}" +
            "}"
        )]
        public static string CreateFamilyInstance(Document doc,
            double x, double y, double z, int typeId, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建族实例", () =>
            {
                // 获取族类型和标高
                FamilySymbol familySymbol = doc.GetElement(new ElementId(typeId)) as FamilySymbol;
                Level level = doc.GetElement(new ElementId(levelId)) as Level;

                // 创建点
                XYZ location = new XYZ(x, y, z);

                // 创建族实例
                FamilyInstance familyInstance = doc.Create.NewFamilyInstance(
                    location, familySymbol, level, StructuralType.NonStructural);

                return familyInstance.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }


        [HandMethod("CreateGroup", "创建组",
            "参数：doc(文档)," +
            " elementIds(元素ID集合)," +
            " name(组名称)；" +
            "用途：创建元素组；" +
            "JSON格式：{" +
            "\"method\":\"CreateGroup\"," +
            "\"params\":{" +
            "\"elementIds\":[1,2,3]," +
            "\"name\":\"新组\"" +
            "}" +
            "}"
        )]
        public static string CreateGroup(Document doc, List<int> elementIds, string name)
        {
            var result = TransactionHelper.Execute(doc, "创建组", () =>
            {
                // 收集元素
                List<ElementId> ids = new List<ElementId>();
                foreach (int idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr));
                }

                // 创建组
                Group group = doc.Create.NewGroup(ids);

                // 设置组名称
                group.Name = name;

                return group.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }



    }
}
