using Autodesk.Revit.DB;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 族参数
    /// </summary>
    public class Model03_rfa_para
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 族Id
        /// </summary>
        public Guid Model01_rfa_id { get; set; }

        /// <summary>
        /// 排序(1开始)
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 参数名称
        /// </summary>
        public string Para_name { get; set; }

        /// <summary>
        /// 参数组(对应ParameterGroup)
        /// </summary>
        public string Para_group { get; set; }

        /// <summary>
        /// 参数类型(对应ParameterType)
        /// </summary>
        public string Para_type { get; set; }

        /// <summary>
        /// 单位类型(对应UnitType)
        /// </summary>
        public string Unit_type { get; set; }

        /// <summary>
        /// 读取参数时的默认值
        /// </summary>
        public string Default_val { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 是类型参数
        /// </summary>
        public int Is_symbol_para { get; set; } = 0;

        #region 新增属性

        /// <summary>
        /// RevitId(用于排序)
        /// </summary>
        [JsonIgnore]
        public int RevitId { get; set; }

        #endregion 新增属性

        public static Model03_rfa_para Cast(Parameter para, Guid rfaId, bool isSymbolPara)
        {
            string tempVal = "";

            //先赋值隔了绷子
            //1.材质Material的StorageType为ElementId
            if (para.Definition.ParameterType == ParameterType.Material)
            {
                tempVal = para.AsValueString();
            }
            else if (para.Definition.ParameterGroup.ToString() == "PG_IDENTITY_DATA") //标识数据 跳过
            {
                return null;
            }
            else
            {
                if (para.StorageType == StorageType.Integer)
                {
                    tempVal = para.AsInteger().ToString();
                }
                else if (para.StorageType == StorageType.String)
                {
                    tempVal = para.AsString();
                }
                else if (para.StorageType == StorageType.Double)
                {
                    tempVal = para.AsDouble().ToMetric().ToString();
                }
            }

            var newModel = new Model03_rfa_para();
            newModel.Id = Guid.NewGuid();
            newModel.Model01_rfa_id = rfaId;

            newModel.Para_name = para.Definition.Name;
            newModel.Para_group = para.Definition.ParameterGroup.ToString();
            newModel.Para_type = para.Definition.ParameterType.ToString();
            newModel.Unit_type = para.Definition.UnitType.ToString();

            newModel.Unit = "";  //TODO 这个再考虑

            newModel.Is_symbol_para = isSymbolPara ? 11 : 10;
            newModel.RevitId = para.Id.IntegerValue;

            newModel.Sort = para.Id.IntegerValue; //原来使用了参数的id当作排序

            newModel.Default_val = tempVal;

            return newModel;
        }
    }
}
