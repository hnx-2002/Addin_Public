using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 接口返回值包装类
    /// 需要指明包装类包装的对象类型 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TPResponse<T>
    {
        /// <summary>
        /// 状态码 默认值1000
        /// </summary>
        public int StatusCode { get; set; } = 1000;

        /// <summary>
        /// 信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 是否错误
        /// </summary>
        public bool? IsError { get; set; }

        /// <summary>
        /// 结果
        /// </summary>
        public T Result { get; set; }
    }

}
