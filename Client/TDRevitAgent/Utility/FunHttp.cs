using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TDRevitAgent
{
    internal class FunHttp
    {
        /// <summary>
        /// 添加通用http方法
        /// </summary>
        /// <param name="request"></param>
        /// <param name="token"></param>
        /// <param name="funcMsg"></param>
        private static void AddCommonHttpParameters(RestRequest request, string funcMsg)
        {
            var token = FunCommon.ReadToken();
            request.AddCookie("tp_token", token);
            request.AddQueryParameter("funcMsg", funcMsg);
            request.AddQueryParameter("version", Config.Rev);
        }

        /// <summary>
        /// Form是否可用
        /// </summary>
        /// <returns></returns>
        public static bool FormAuth()
        {
            try
            {
                var url = Config.APIUrl + "/" + Config.ToolCode + "/Form/FormAuth";
                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                AddCommonHttpParameters(request, "窗口鉴权");
                var response = client.Execute(request);
                //MessageBox.Show(url + "\r\n" + response.Content + "\r\n" + response.StatusDescription);
                var res = JsonConvert.DeserializeObject<TPResponse<bool>>(response.Content);

                return res.Result;
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                //MessageBox.Show(error);
                return false;
            }
        }

        /// <summary>
        /// dlls压缩包
        /// </summary>
        /// <returns></returns>
        public static (bool, string, byte[]) DownloadDlls()
        {
            try
            {
                var url = Config.APIUrl + "/" + Config.ToolCode + "/Revit_dll/DownloadAllDlls";
                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                AddCommonHttpParameters(request, "获取dll的Zip包");
                var response = client.Execute(request);

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    return (false, "获取失败", null);
                }

                return (true, "OK", response.RawBytes);
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                //MessageBox.Show(error);
                return (false, error, null);
            }
        }

        public static (bool, string, AgentResponse) SendRequest(string userInput)
        {
            var jo = new JObject();
            jo["QuestionContent"] = userInput;


            string fullUrl = $"{Config.APIUrl}/Flow2Layout/Revit_dll/AskRevitAI";

            var client = new RestClient(fullUrl);
            client.Timeout = -1;

            var request = new RestRequest(Method.POST);
            AddCommonHttpParameters(request, "向AI提问");
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json",
                jo.ToString(), ParameterType.RequestBody);

            var response = client.Execute(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                return (false, $"接口返回错误：{response.StatusCode} - {response.ErrorMessage}", null);
            }

            try
            {
                var res = JsonConvert.DeserializeObject<TPResponse<AgentResponse>>(response.Content);

                return (true, "OK", res.Result);

                //// 后面解析逻辑不变
                //string responseJson = response.Content;
                //dynamic responseObj = JsonConvert.DeserializeObject(responseJson);
                //string aiAnswer = responseObj.result?.ToString() ?? string.Empty;

                //// 2. 直接转成实体类（不再重复手写字段）
                //RevitAIActionResponse action = JsonConvert.DeserializeObject<RevitAIActionResponse>(aiAnswer);
                //// 3. 直接映射到 AgentResponse
                //return new AgentResponse
                //{
                //    Success = true,
                //    Message = "AI调用成功",
                //    MethodName = action.method_name,
                //    Parameters = action.input_parameters as JArray ?? new JArray(),
                //    IsFinished = action.is_finished,
                //    LibraryName = action.library_name
                //};

            }
            catch (Exception ex)
            {
                //return new AgentResponse
                //{
                //    Success = false,
                //    Message = $"请求异常：{ex.Message}",
                //    MethodName = "",
                //    Parameters = new JArray()
                //};

                return (false, ex.ToString(), null);
            }
        }
    }
}
