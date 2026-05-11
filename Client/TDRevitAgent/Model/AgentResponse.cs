using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDRevitAgent
{
    /// <summary>
    /// 接口返回的结果
    /// </summary>
    public class AgentResponse
    {

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 方法名
        /// </summary>
        public string Method_name { get; set; }

        /// <summary>
        /// 参数集合
        /// </summary>
        public List<Input_parameter> Input_parameters { get; set; }

        /// <summary>
        /// 是否完成
        /// </summary>
        public bool Is_finished { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Library_name { get; set; }
    }
}
