using Newtonsoft.Json;
using RestSharp;
using System;
using System.Threading.Tasks;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// 
/// </summary>
public class FunHttp_BC
{
    /// <summary>
    /// 创建任务
    /// </summary>
    /// <param name="baseUrl"></param>
    /// <param name="token"></param>
    /// <param name="bcTask"></param> 
    public static Res_BCResult CreateTask(string baseUrl, string token, Req_BCTask bcTask)
    {
        if (baseUrl.EndsWith("/"))
        {
            baseUrl = baseUrl.Substring(0, baseUrl.Length - 1);
        }

        var url = baseUrl + "/PTools_BC/BCTask/AddTask";
        var options = new RestClientOptions(url)
        {
            ThrowOnAnyError = false,
        };

        var client = new RestClient(options);
        var request = new RestRequest(url, Method.Post);
        request.AddCookie("tp_token", token, baseUrl, FunCommon.GetDomainByURL(baseUrl));
        request.AddJsonBody(bcTask);

        var response = client.ExecuteAsync(request)
            .GetAwaiter().GetResult();

        try
        {
            var res = JsonConvert.DeserializeObject<TPResponse<Res_BCResult>>(response.Content);
            return res.Result;
        }
        catch (Exception ex)
        {
            FunConsole.Log("出错，接口数据为：" + response.Content +
                "\r\n" + ex.ToString(), ConsoleColor.Red);
            throw;
        }
    }

    /// <summary>
    /// 获取族文件
    /// </summary>
    /// <param name="baseUrl"></param>
    /// <param name="token"></param>
    /// <param name="taskId"></param>
    /// <returns></returns>
    public static Res_BCFile GetBCRfa(string baseUrl, string token, Guid taskId)
    {
        if (baseUrl.EndsWith("/"))
        {
            baseUrl = baseUrl.Substring(0, baseUrl.Length - 1);
        }

        var url = baseUrl + "/PTools_BC/BCTask/GetRfaFile/" +
            taskId.ToString() + "?from=aHR0cDovLzEwLjIuODAuMjk6ODAwMA==";
        var options = new RestClientOptions(url)
        {
            ThrowOnAnyError = false,
        };

        var client = new RestClient(options);
        var request = new RestRequest(url, Method.Get);
        request.AddCookie("tp_token", token, baseUrl, FunCommon.GetDomainByURL(baseUrl));

        var response = client.ExecuteAsync(request)
            .GetAwaiter().GetResult();

        try
        {
            var res = JsonConvert.DeserializeObject<TPResponse<Res_BCFile>>(response.Content);
            return res.Result;
        }
        catch (Exception ex)
        {
            FunConsole.Log("出错，接口数据为：" + response.Content +
                "\r\n" + ex.ToString(), ConsoleColor.Red);
            throw;
        }
    }

}
