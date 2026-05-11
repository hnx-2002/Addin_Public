using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace TDRevitHand
{
    /// <summary>
    /// 通用错误处理器，用于处理Revit操作中的错误和警告
    /// </summary>
    public class GenericFailurePreprocessor : IFailuresPreprocessor
    {
        public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor)
        {
            IList<FailureMessageAccessor> failureMessages = failuresAccessor.GetFailureMessages();
            if (failureMessages.Count == 0)
                return FailureProcessingResult.Continue;

            foreach (FailureMessageAccessor fma in failureMessages)
            {
                if (fma.GetSeverity() == FailureSeverity.Error)
                {
                    if (fma.HasResolutions())
                        failuresAccessor.ResolveFailure(fma);
                }
                else if (fma.GetSeverity() == FailureSeverity.Warning)
                {
                    failuresAccessor.DeleteWarning(fma);
                }
            }
            return FailureProcessingResult.ProceedWithCommit;
        }
    }
}