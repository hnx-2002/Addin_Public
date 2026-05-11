using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipListBatchUploader;

public partial class Equiplist01_task
{
    /// <summary>
    /// Id{MenuBase:设备表任务}{Option:task_title,id}
    /// </summary> 
    public Guid Id { get; set; }

    /// <summary>
    /// 任务标题{Search}
    /// </summary> 
    public string Task_title { get; set; }

    /// <summary>
    /// 项目编号{Search}
    /// </summary> 
    public string Project_code { get; set; }

    /// <summary>
    /// 子项编号{Search}
    /// </summary> 
    public string Workshop_code { get; set; }

    /// <summary>
    /// 设备表{Frontend:FilePath}{Download}{Preview}
    /// </summary> 
    public string Equip_list_path { get; set; }

    /// <summary>
    /// 资源文件名称{Search}{Validate:NotEmpty}
    /// </summary> 
    public string File_name { get; set; }

    /// <summary>
    /// 文件扩展名{Search}
    /// </summary> 
    public string File_ext { get; set; }

    /// <summary>
    /// 文件大小{Frontend:Number}
    /// </summary> 
    public long File_size { get; set; }

    /// <summary>
    /// 状态{Frontend:Select(10:新建,11:解析中,12:解析成功,13:解析失败,21:转化中,22:转化成功,23:转化失败,30:错误)}
    /// </summary> 
    public int Status { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary> 
    public string Error_text { get; set; }

    public static Equiplist01_task Cast(string originPath, string uploadResPath)
    {
        var fileName = Path.GetFileName(originPath);
        var fileExt = Path.GetExtension(originPath);
        var fileInfo = new FileInfo(originPath);
        var fileSize = fileInfo.Length;

        var projectCode = "";
        var workshopCode = "";

        var sets = fileName.Split("-");
        if (sets.Length > 2)
        {
            projectCode = sets[0];
            workshopCode = sets[1];
        }

        var newModel = new Equiplist01_task();
        newModel.Id = Guid.Empty;
        newModel.Task_title = fileName;
        newModel.Project_code = projectCode;
        newModel.Workshop_code = workshopCode;
        newModel.Equip_list_path = uploadResPath;
        newModel.File_name = fileName;
        newModel.File_ext = fileExt;
        newModel.File_size = fileSize;
        newModel.Status = 10;
        newModel.Error_text = "";
        return newModel;
    }

}
