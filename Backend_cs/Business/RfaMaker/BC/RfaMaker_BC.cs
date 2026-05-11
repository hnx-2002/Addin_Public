namespace Flow2Layout;

/// <summary>
/// 创建胶带机族的工具
/// </summary>
public class RfaMaker_BC
{
    //{
    //    "id": "ce202603-2315-2524-7641-154b9376e0ed",
    //    "createUserAccount": "1713",
    //    "createUserName": "王汝贤",
    //    "createTime": "2026-03-23T15:25:25",
    //    "taskName": "511BC02_wrx测试",
    //    "status": "完成",
    //    "failReason": "dxf图形中头轮选取直径偏大，最小可选用Ø400mm，若修改dxf文件请重新上传，不修改将按此生成胶带机。",
    //    "modelPath": null,
    //    "glbPath": null,
    //    "materialName": "熟料",
    //    "particleMaxSize": 25,
    //    "blockPersent": 10,
    //    "materialStandard": "TCDRI",
    //    "bulkDensity": 1.3,
    //    "staticAngle": 33,
    //    "capacity": 100,
    //    "beltWidth": 1000,
    //    "speed": 1.25,
    //    "upperIdlerType": "35°槽形托辊",
    //    "lowerIdlerType": "单辊式平形下托辊",
    //    "chuteType": "喇叭口",
    //    "beltHeight": 1000,
    //    "rainCover": 0,
    //    "hoodType": "普通漏斗",
    //    "layoutPara": {
    //        "DipHead": 6.936964074430711,
    //        "DipTail": 6.936964074430711,
    //        "Pulleys": [
    //            {
    //                "Type": "头轮",
    //                "Length": 0,
    //                "IfDrive": false,
    //                "DiameterCal": 0,
    //                "CircleCenter": {
    //                    "X": -62537.00879763892,
    //                    "Y": 6569.5550783749695
    //                },
    //                "DiameterTheory": 0,
    //                "RecognizeRadius": 314.9999798668491,
    //                "DiameterRecognize": 630
    //            },
    //            {
    //                "Type": "尾轮",
    //                "Length": 0,
    //                "IfDrive": false,
    //                "DiameterCal": 0,
    //                "CircleCenter": {
    //                    "X": -35537.00879763891,
    //                    "Y": 3350.000000000053
    //                },
    //                "DiameterTheory": 0,
    //                "RecognizeRadius": 250.0000000000007,
    //                "DiameterRecognize": 500
    //            }
    //        ],
    //        "DipTension": -1,
    //        "HasArcPart": false,
    //        "LiftHeight": 3284.079234318274,
    //        "TakeupType": null,
    //        "DxfBeltPath": [
    //            {
    //                "Id": "00000000-0000-0000-0000-000000000000",
    //                "Type": "直线",
    //                "Layer": null,
    //                "Owner": "",
    //                "Radius": 0,
    //                "EndAngle": 0,
    //                "EndPoint": {
    //                    "X": -35506.81447613151,
    //                    "Y": 3598.169907419765
    //                },
    //                "Linetype": null,
    //                "MaxPoint": {
    //                    "X": -35506.81447613151,
    //                    "Y": 6882.249141738039
    //                },
    //                "MinPoint": {
    //                    "X": -62498.96395497123,
    //                    "Y": 3598.169907419765
    //                },
    //                "Vertexes": [
    //                    {
    //                        "X": -62498.96395497123,
    //                        "Y": 6882.249141738039
    //                    },
    //                    {
    //                        "X": -35506.81447613151,
    //                        "Y": 3598.169907419765
    //                    }
    //                ],
    //                "EntityType": null,
    //                "StartAngle": 0,
    //                "StartPoint": {
    //                    "X": -62498.96395497123,
    //                    "Y": 6882.249141738039
    //                },
    //                "ArcMidPoint": {
    //                    "X": 0,
    //                    "Y": 0
    //                },
    //                "CircleCenter": {
    //                    "X": 0,
    //                    "Y": 0
    //                }
    //            }
    //        ],
    //        "IsReversible": false,
    //        "UpwardDipMax": -1,
    //        "ConveyDistance": 26992.14947883972,
    //        "ConveyorLength": 27191.199125917705,
    //        "DownwardDipMax": -1,
    //        "ChuteTotalLength": 0,
    //        "IfConveyDirectonX": false,
    //        "ListConvexArcAngle": [],
    //        "ListReceiveMaterial": [
    //            {
    //                "Point": {
    //                    "X": -38305,
    //                    "Y": 3938.619376992779
    //                },
    //                "DipReceive": 6.936964074430711,
    //                "IfChuteConnect": false,
    //                "DistanceOfPointAndChuteHead": 0
    //            }
    //        ],
    //        "IntersectPointTakeup": null,
    //        "ReceiveMaterialPointNum": 1,
    //        "LengthOfVerticalGravityTakeupToHeadPulley": 0,
    //        "HorizontalDistanceOfVerticalGravityTakeupToHeadPulley": 0
    //    },
    //    "beltType": null,
    //    "frictionFactor_DrivePulley_Belt": 0.35,
    //    "simulateFrictionFactor": 0.022,
    //    "cushionType": "缓冲托辊",
    //    "cushionFrictionFactor": 0.64,
    //    "headCleanerNum": 2,
    //    "runningTime": 20,
    //    "inputType": 1,
    //    "driveForm": "左前",
    //    "driveType": "Y-DBY/DCY",
    //    "remark": "",
    //    "ifConveyDirectonX": 0,
    //    "takeupType": 0,
    //    "liftHeight": 0,
    //    "conveyDistance": 0,
    //    "liftType": 0,
    //    "dip": 0,
    //    "pulleyHeadDiameter": 0,
    //    "takeupDistanceToHead": 0,
    //    "layoutForm": { }
    //}

    //返回值
    //    "resStatus": true,
    //    "result": "完成",
    //    "detail": "dxf图形中头轮选取直径偏大，最小可选用Ø400mm，若修改dxf文件请重新上传，不修改将按此生成胶带机。",
    //    "taskId": "ce202603-2315-2617-3010-46924374756a"
}
