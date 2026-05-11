using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    public class Dict_revit01_para_group
    {
        /// <summary>
        /// 主键Id
        /// </summary> 
        public Guid Id { get; set; }

        /// <summary>
        /// Revit中的排序
        /// </summary> 
        public string Revit_sort { get; set; }

        /// <summary>
        /// 参数分组
        /// </summary> 
        public string Group_type_key { get; set; }

        /// <summary>
        /// 分组名称
        /// </summary>
        public string Group_type_val { get; set; }


    }
}
