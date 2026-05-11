using NetTaste;
using RestSharp;
using System;

namespace Flow2Layout;

/// <summary>
/// 历史记录需要携带的信息
/// </summary>
public class ChatHistory
{
    /// <summary>
    /// 
    /// </summary>
    public string UserQuestion { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string KnowledgeContext { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string AiResponse { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="question"></param>
    /// <param name="context"></param>
    /// <param name="textResponse"></param>
    /// <param name="errorMsg"></param>
    /// <returns></returns>
    public static ChatHistory New(string question, string context, string textResponse, string errorMsg)
    {
        var newModel = new ChatHistory();
        newModel.UserQuestion = question;
        newModel.KnowledgeContext = context;
        newModel.AiResponse = textResponse;
        newModel.ErrorMessage = errorMsg;
        return newModel;
    }
}
