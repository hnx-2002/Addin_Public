using Autodesk.Revit.DB;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 族信息
    /// </summary>
    internal class Model01_rfa
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string Project_code { get; set; }

        /// <summary>
        /// 子项编号
        /// </summary>
        public string Workshop_code { get; set; }

        /// <summary>
        /// 族实例Id
        /// </summary>
        public int Instance_id { get; set; }

        /// <summary>
        /// 族类型名
        /// </summary>
        public string Symbol_name { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string Equip_code { get; set; }

        /// <summary>
        /// 族文件地址
        /// </summary>
        public string Rfa_path { get; set; }

        /// <summary>
        /// 族预览地址
        /// </summary>
        public string Glb_path { get; set; }

        /// <summary>
        /// 族文件名称
        /// </summary>
        public string File_name { get; set; }

        /// <summary>
        /// 族文件大小
        /// </summary>
        public int File_size { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string Equip_name { get; set; }

        /// <summary>
        /// 族类型
        /// </summary>
        public int is_from_history { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="familyInstance"></param>
        /// <param name="projectCode"></param>
        /// <param name="workshopCode"></param>
        /// <param name="saveDir"></param>
        /// <returns></returns>
        public static Model01_rfa NewInRvt(FamilyInstance familyInstance,
            string projectCode, string workshopCode, 
            int rfaFileSize, int isFromHistory)
        {
            var newModel = new Model01_rfa();
            newModel.Id = Guid.NewGuid();
            newModel.Project_code = projectCode;
            newModel.Workshop_code = workshopCode;
            newModel.Instance_id = familyInstance.Id.IntegerValue;
            newModel.Symbol_name = familyInstance.Symbol.Name;
            newModel.Equip_code = OptParas.GetParaMark(familyInstance);
            newModel.File_name = familyInstance.Symbol.Family.Name;
            newModel.Rfa_path = "";
            newModel.Glb_path = "";
            newModel.Equip_name = familyInstance.Symbol.Name;
            newModel.File_size = rfaFileSize;
            newModel.is_from_history = isFromHistory;
            return newModel;
        }
    }
}
