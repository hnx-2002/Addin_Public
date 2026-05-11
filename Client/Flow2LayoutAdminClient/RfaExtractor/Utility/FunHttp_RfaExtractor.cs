using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;

namespace Flow2LayoutAdminClient
{
    internal class FunHttp_RfaExtractor
    {
        /// <summary>
        /// 导出glb文件
        /// </summary> 
        /// <returns></returns>
        public static (bool Status, string Msg, List<Dict_revit01_para_group>) GetParaGroupDict()
        {
            try
            {
                var url = Config.APIUrl + "/Flow2Layout/Dict_revit01_para_group/GetDict";
                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddCookie("tp_token", FunCommon.ReadToken());

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var res = JsonConvert.DeserializeObject<TPResponse<List<Dict_revit01_para_group>>>(response.Content);

                    return (true, "OK", res.Result);
                }
                else
                {
                    return (false, response.StatusCode.ToString(), null);
                }
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return (false, error, null);
            }
        }

        /// <summary>
        /// 根据项目号，获取所有的设备编号
        /// </summary> 
        /// <returns></returns>
        public static (bool Status, string Msg, List<string>) GetEquipCodesByProjectCode(string projectCode)
        {
            try
            {

                var jo = new JObject();
                jo["projectCode"] = projectCode;

                var url = Config.APIUrl + "/Flow2Layout/Equiplist02_equip/GetEquipCodesByProjectCode";
                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddCookie("tp_token", FunCommon.ReadToken());
                request.AddParameter("application/json", jo.ToString(),
                    ParameterType.RequestBody);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var res = JsonConvert.DeserializeObject<TPResponse<List<string>>>(response.Content);

                    return (true, "OK", res.Result);
                }
                else
                {
                    return (false, response.StatusCode.ToString(), null);
                }
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return (false, error, null);
            }
        }

        /// <summary>
        /// 上传设备信息ZIP文件到服务器
        /// </summary>
        /// <param name="zipFilePath">ZIP文件路径</param>
        /// <returns>操作结果</returns>
        public static (bool, string) UploadEquipInfoForm(string backendPath)
        {
            var jo = new JObject();
            jo["filePath"] = backendPath;

            try
            {
                // 构建API请求URL
                var url = Config.APIUrl.TrimEnd('/') + "/Flow2Layout/Model01_rfa/AddModelByZip";
                var client = new RestClient(url);
                client.Timeout = -1;

                // 创建POST请求
                var request = new RestRequest(Method.POST);
                request.AddCookie("tp_token", FunCommon.ReadToken());
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", jo.ToString(),
                    RestSharp.ParameterType.RequestBody);

                // 执行请求
                var response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var res = JsonConvert.DeserializeObject<TPResponse<Res_2Para>>(response.Content);
                    return (true, "OK");
                }
                else
                {
                    return (false, response.StatusCode.ToString());
                }
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return (false, error);
            }
        }



    }
}
