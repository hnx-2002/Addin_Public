using Autodesk.Revit.DB;
using System;

namespace TDRevitHand
{
    /// <summary>
    /// 事务辅助类，用于封装Revit事务操作
    /// </summary>
    public static class TransactionHelper
    {
        /// <summary>
        /// 执行带事务的操作
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="doc">Revit文档</param>
        /// <param name="transactionName">事务名称</param>
        /// <param name="action">需要执行的操作</param>
        /// <returns>操作结果</returns>
        public static TransactionResult<T> Execute<T>(Document doc, string transactionName, Func<T> action)
        {
            using (Transaction trans = new Transaction(doc, transactionName))
            {
                try
                {
                    trans.Start();
                    T result = action();
                    trans.Commit();
                    return new TransactionResult<T>(true, result);
                }
                catch (Exception ex)
                {
                    trans.RollBack();
                    return new TransactionResult<T>(false, default, ex.Message);
                }
            }
        }

        /// <summary>
        /// 执行带事务的操作（无返回值）
        /// </summary>
        /// <param name="doc">Revit文档</param>
        /// <param name="transactionName">事务名称</param>
        /// <param name="action">需要执行的操作</param>
        /// <returns>操作是否成功</returns>
        public static TransactionResult<bool> Execute(Document doc, string transactionName, Action action)
        {
            using (Transaction trans = new Transaction(doc, transactionName))
            {
                try
                {
                    trans.Start();
                    action();
                    trans.Commit();
                    return new TransactionResult<bool>(true, true);
                }
                catch (Exception ex)
                {
                    trans.RollBack();
                    return new TransactionResult<bool>(false, false, ex.Message);
                }
            }
        }
    }

    public class TransactionResult<T>
    {
        public T ResultValue { get; set; }
        public bool Status { get; set; }
        public string ErrorMessage { get; set; }

        public TransactionResult(bool status, T value = default, string errorMessage = null)
        {
            Status = status;
            ResultValue = value;
            ErrorMessage = errorMessage;
        }
    }

}
