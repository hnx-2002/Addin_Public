using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 上传单个文件，返回值
    /// </summary>
    public class Res_UploadFile
    {
        /// <summary>
        /// 上传状态
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        /// 结论消息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 文件完整路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// MD5编码
        /// </summary>
        public string MD5 { get; set; }

        /// <summary>
        /// 创建失败返回值
        /// </summary>
        /// <param name="error"></param>
        /// <returns></returns>
        public static Res_UploadFile Error(string error)
        {
            return new Res_UploadFile
            {
                Status = false,
                Msg = error,
                FilePath = null
            };
        }

    }

}
