using System;
using System.Collections.Generic;

namespace Flow2Layout;

/// <summary>
/// 胶带机任务
/// </summary>
public class Req_BCTask
{
    /// <summary>
    /// Id
    /// </summary>
    public Guid Id { get; set; }

    #region 任务信息参数

    /// <summary>
    /// 创建人账号{Search}
    /// </summary>
    public string CreateUserAccount { get; set; }

    /// <summary>
    /// 创建人姓名
    /// </summary>
    public string CreateUserName { get; set; }

    /// <summary>
    /// 创建时间{Default:Now}
    /// </summary>
    public DateTime CreateTime { get; set; } = DateTime.Now;

    /// <summary>
    /// 任务名称
    /// </summary>
    public string TaskName { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// 失败原因
    /// </summary>
    public string FailReason { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    #endregion 任务信息参数

    #region 表单入参

    /// <summary>
    /// 物料标准(为Dict_MaterialBulkDensity.Supplier)
    /// </summary>
    public string MaterialStandard { get; set; } = "TCDRI";

    /// <summary>
    /// 物料名称，设备表
    /// </summary>
    public string MaterialName { get; set; }

    /// <summary>
    /// 容重(t/m3)，跟物料名称查表
    /// </summary>
    public double BulkDensity { get; set; }

    /// <summary>
    /// 最大粒度(mm)，跟物料名称查表
    /// </summary>
    public double ParticleMaxSize { get; set; }

    /// <summary>
    /// 静堆积角(°)，跟物料名称查表
    /// </summary>
    public int StaticAngle { get; set; }

    /// <summary>
    /// 大块含量(%)(1.10%，2.20%，3.50%，4.100%)
    /// </summary>
    public int BlockPersent { get; set; } = 20;

    /// <summary>
    /// 输送能力(m3/h), 设备表
    /// </summary>
    public double Capacity { get; set; }

    /// <summary>
    /// 带宽(mm), 设备表
    /// </summary>
    public int BeltWidth { get; set; }

    /// <summary>
    /// 带速(m/s), 设备表
    /// </summary>
    public double Speed { get; set; }

    /// <summary>
    /// 上托辊形式(见选型图){Default:35°槽形托辊}
    /// </summary>
    public string UpperIdlerType { get; set; } = "35°槽形托辊";

    /// <summary>
    /// 下托辊形式(见选型图){Default:单辊式平形上托辊}
    /// </summary>
    public string LowerIdlerType { get; set; } = "单辊式平形上托辊";


    /// <summary>
    /// 导料槽形式(喇叭口,矩形口)
    /// </summary>
    public string ChuteType { get; set; } = "喇叭口";      

    /// <summary>
    /// 带面高度(mm)
    /// </summary>
    public double BeltHeight { get { return (double)BeltWidth; } }

    /// <summary>
    /// 是否带防雨罩(0无1有){Default:0}
    /// </summary>
    public int RainCover { get; set; } = 0;

    /// <summary>
    /// 头罩形式
    /// </summary>
    public string HoodType { get; set; } = "普通漏斗";

    /// <summary>
    /// 胶带类型
    /// </summary>
    public string BeltType { get; set; } = "";

    /// <summary>
    /// 用户是否指定胶带类型
    /// </summary>
    public bool IfInputBeltType { get; set; } = false;

    /// <summary>
    /// 传动滚筒与橡胶面输送带间的摩擦系数μ(计算输送张力，P50 按表中建议填写入参){Default:0.35}
    /// </summary>
    public double FrictionFactor_DrivePulley_Belt { get; set; } = 0.35;

    /// <summary>
    /// 模拟摩擦系数(计算阻力){Default:0.022}
    /// </summary>
    public double SimulateFrictionFactor { get; set; } = 0.022;

    /// <summary>
    /// 缓冲装置形式(缓冲托辊,缓冲床){Default:缓冲托辊}
    /// </summary>
    public string CushionType { get; set; } = "缓冲托辊";

    /// <summary>
    /// 缓冲床摩擦系数{Default:0.64}
    /// </summary>
    public double CushionFrictionFactor { get; set; } = 0.64;

    /// <summary>
    /// 头部清扫器个数(个){Default:2}
    /// </summary>
    public int HeadCleanerNum { get; set; } = 2;

    /// <summary>
    /// 每天运行时间(h){Default:20}
    /// </summary>
    public int RunningTime { get; set; } = 20;

    /// <summary>
    /// 布置参数录入形式(1文件解析  2.参数录入)
    /// </summary>
    public int InputType { get; set; } = 2;

    /// <summary>
    /// 驱动形式(左前、左后、右前、右后)，设备表
    /// </summary>
    public string DriveForm { get; set; }

    /// <summary>
    /// 驱动类型(Y-ZLY/ZSY、Y-DBY/DCY)
    /// </summary>
    public string DriveType { get; set; } = "Y-ZLY/ZSY";

    /// <summary>
    /// 表单输入的胶带机布置参数(接到后转化为LayoutPara)
    /// </summary>
    public BCLayoutForm LayoutForm { get; set; }

    #endregion 表单入参 

    /// <summary>
    /// 
    /// </summary>
    /// <param name="BCTaskId">任务Id</param>
    /// <param name="account">账号</param>
    /// <param name="username">姓名</param>
    /// <param name="taskName">任务名(设备编号)</param>
    /// <param name="materialName">材料名，来自设备表，要到库中检索</param>
    /// <param name="capacity">输送能力(double,m3/h)</param>
    /// <param name="beltWidth">带宽(int,mm)</param>
    /// <param name="speed">带速(double, m/s)</param>
    /// <param name="rainCover">要不要防雨罩(int,0无1有)</param>
    /// <param name="driveForm">传动形式(string,左前，左后，右前，右后)</param>
    /// <param name="length">输送长度(double,mm)</param>
    /// <param name="height">提升高度(double,mm)</param>
    /// <param name="takeupType">拉紧类型(int,1垂直张紧，2螺旋或车式)</param>
    /// <param name="headPulleyDiameter">头轮直径(int,mm)</param>
    /// <returns></returns>
    public static Req_BCTask Cast(Guid BCTaskId,
        string account, string username, string taskName, string materialName,
        double capacity, int beltWidth, double speed, int rainCover, string driveForm,
        double length, double height, int takeupType, int headPulleyDiameter)
    {
        var newModel = new Req_BCTask();
        newModel.Id = BCTaskId;
        newModel.CreateUserAccount = account;
        newModel.CreateUserName = username;
        newModel.CreateTime = DateTime.Now;
        newModel.TaskName = taskName;
        //newModel.Status = inClass.Status;
        //newModel.FailReason = inClass.FailReason;
        //newModel.Remark = inClass.Remark;
        newModel.MaterialStandard = "TCDRI";
        newModel.MaterialName = materialName;


        //TODO 根据设备表过来的materialName,通过一个程序解析四个参数
        //容重，最大粒度，静堆积角，大块含量
        //newModel.BulkDensity = inClass.BulkDensity;
        //newModel.ParticleMaxSize = inClass.ParticleMaxSize;
        //newModel.StaticAngle = inClass.StaticAngle;
        //newModel.BlockPersent = inClass.BlockPersent;

        newModel.Capacity = capacity;
        newModel.BeltWidth = beltWidth;
        newModel.Speed = speed;

        newModel.UpperIdlerType = "35°槽形托辊";
        newModel.LowerIdlerType = "单辊式平形上托辊";
        newModel.ChuteType = "喇叭口";
        newModel.RainCover = rainCover;
        newModel.HoodType = "普通漏斗";
        newModel.BeltType = "";
        newModel.IfInputBeltType = false;
        newModel.FrictionFactor_DrivePulley_Belt = 0.35;
        newModel.SimulateFrictionFactor = 0.022;
        newModel.CushionType = "缓冲托辊";
        newModel.CushionFrictionFactor = 0.64;
        newModel.HeadCleanerNum = 2;
        newModel.RunningTime = 20;
        newModel.InputType = 2;
        newModel.DriveForm = driveForm;
        newModel.DriveType = "Y-ZLY/ZSY";
        newModel.LayoutForm = BCLayoutForm.Cast(length, height, takeupType, headPulleyDiameter);
        return newModel;
    }
}
