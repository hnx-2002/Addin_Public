using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    internal class OptFailure
    {
        /// <summary>
        /// 错误处理方法
        /// </summary>
        /// <param name="transload"></param>
        public static void DealwithFailure(Transaction transload)
        {
            FailureHandlingOptions optionFail = transload.GetFailureHandlingOptions();
            optionFail.SetFailuresPreprocessor(new FailuresProcessor());
            transload.SetFailureHandlingOptions(optionFail);
        }

    }


    /// <summary>
    /// 失败处理器
    /// </summary>
    internal class FailuresProcessor : IFailuresPreprocessor
    {
        public FailureProcessingResult PreprocessFailures(
            FailuresAccessor failuresAccessor)
        {
            // 获取所有的失败信息
            IList<FailureMessageAccessor> list = failuresAccessor.GetFailureMessages();

            if (list.Count() == 0)
            {
                return FailureProcessingResult.Continue;
            }

            foreach (var item in list)
            {
                // 如果是错误，就选择解决
                if (item.GetSeverity() == FailureSeverity.Error)
                {
                    if (item.HasResolutions())
                    {
                        failuresAccessor.ResolveFailure(item);
                    }
                }

                //如果是警告，就删除弹框
                if (item.GetSeverity() == FailureSeverity.Warning)
                {
                    failuresAccessor.DeleteWarning(item);
                }
            }
            return FailureProcessingResult.ProceedWithCommit;
        }
    }

}
