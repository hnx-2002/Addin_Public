using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 文件小块传输完成
    /// </summary>
    public class FileChunkFinish
    {
        /// <summary>
        /// 向OSS申请的uploadId
        /// </summary>
        public string UploadId { get; set; }

        /// <summary>
        /// 任务Id
        /// </summary>
        public Guid TaskId { get; set; }

        /// <summary>
        /// 块数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 哈希码
        /// </summary>
        public string HashCode { get; set; }
    }

}
