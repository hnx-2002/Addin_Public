using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutClient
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
    }
}
