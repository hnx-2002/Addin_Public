namespace Flow2Layout;

/// <summary>
/// 表单输入的胶带机布置参数
/// </summary>
public class BCLayoutForm
{
    /// <summary>
    /// 输送方向是否+X方向(默认0)
    /// </summary>
    public int IfConveyDirectonX { get; set; } = 0;

    /// <summary>
    /// 输送距离(mm), 设备表
    /// </summary>
    public double ConveyDistance { get; set; }

    /// <summary>
    /// 提升形式(1→倾斜角度  2→提升高度 默认1) ，来自设备表，判断水平和倾斜能支持
    /// </summary>
    public int LiftType { get; set; }

    /// <summary>
    /// 倾斜角度(°)，来自设备表
    /// </summary>
    public double Dip { get; set; }

    /// <summary>
    /// 提升高度(mm,为上下行绝对值最大的，可负)，来自设备表
    /// </summary>
    public double LiftHeight { get; set; }

    /// <summary>
    /// 拉紧形式(1→垂直式重锤拉紧，2→尾部螺旋拉紧或车式拉紧)，来自设备表
    /// </summary>
    public int TakeupType { get; set; }

    /// <summary>
    /// 头轮直径(mm)，AI尝试 400，500，630，800，1000
    /// </summary>
    public int PulleyHeadDiameter { get; set; }

    /// <summary>
    /// 垂直式重锤拉紧距头轮中心水平距离(mm)
    /// </summary>
    public double TakeupDistanceToHead
    {
        get
        {
            return ConveyDistance * 0.3;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="length"></param>
    /// <param name="height"></param>
    /// <param name="takeupType"></param>
    /// <param name="headPulleyDiameter"></param>
    /// <returns></returns>
    public static BCLayoutForm Cast(double length, double height, int takeupType, int headPulleyDiameter)
    {
        var newModel = new BCLayoutForm();
        newModel.IfConveyDirectonX = 0;
        newModel.ConveyDistance = length;
        newModel.LiftType = 2;
        newModel.Dip = -1;
        newModel.LiftHeight = height;
        newModel.TakeupType = takeupType;
        newModel.PulleyHeadDiameter = headPulleyDiameter;
        return newModel;
    }
}