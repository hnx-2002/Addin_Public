using Autodesk.Revit.DB;
using System;
using System.IO;

namespace Flow2LayoutAdminClient
{
    internal class OptRfaFile
    {
        /// <summary>
        /// 从FamilyInstance提取族文件为byte[]
        /// </summary>
        /// <param name="doc">当前项目文档</param>
        /// <param name="familyInstance">族实例</param>
        /// <returns>族文件的byte[]</returns>
        public static (bool, string, byte[]) ExtractFamilyBytes(
            Document doc, FamilyInstance familyInstance)
        {
            if (familyInstance == null)
            {
                return (false, "族实例为空", null);
            }

            // 1. 获取族
            Family family = familyInstance.Symbol.Family;

            // 2. 编辑族文档
            Document familyDoc = doc.EditFamily(family);
            if (familyDoc == null)
            {
                return (false, "无法编辑族，可能该族不可编辑或已被删除。", null);
            }

            // 3. 使用事务处理可能的约束错误
            try
            {
                using (Transaction trans = new Transaction(familyDoc, "处理族文档"))
                {
                    trans.Start();
                    OptFailure.DealwithFailure(trans);
                    trans.Commit();
                }
            }
            catch (Exception ex)
            {
                // 忽略事务处理中的错误，继续保存族文档
                System.Diagnostics.Debug.WriteLine($"事务处理警告: {ex.Message}");
            }
            // 3. 创建临时文件路径
            string tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.rfa");

            try
            {
                // 4. 另存为临时文件
                SaveAsOptions saveOptions = new SaveAsOptions
                {
                    OverwriteExistingFile = true,
                    Compact = true // 压缩文件，减小体积
                };

                familyDoc.SaveAs(tempPath, saveOptions);

                // 5. 关闭族文档（不保存回项目）
                familyDoc.Close(false);

                // 6. 读取文件为byte[]
                byte[] fileBytes = File.ReadAllBytes(tempPath);

                return (true, "OK", fileBytes);
            }
            finally
            {
                // 7. 清理临时文件（确保即使发生异常也会执行）
                if (File.Exists(tempPath))
                {
                    try
                    {
                        File.Delete(tempPath);
                    }
                    catch (Exception ex)
                    {
                        // 记录日志或处理删除失败的情况
                        System.Diagnostics.Debug.WriteLine($"删除临时文件失败: {ex.Message}");
                    }
                }
            }


        }

    }
}
