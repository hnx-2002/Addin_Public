using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TPModel_gltf;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Flow2LayoutAdminClient
{
    internal class FunHttp
    {
        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns></returns>
        public static Res_UploadFile UploadFile(string baseUrl, string filePath)
        {
            var url = baseUrl.TrimEnd('/') + "/T2ACore/UploadFile/UploadFile";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);

            request.AddCookie("tp_token", FunCommon.ReadToken());
            request.AddFile("files", filePath);

            var response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    var res = JsonConvert.DeserializeObject<TPResponse<Res_UploadFile>>(response.Content);
                    return res.Result;
                }
                catch (Exception ex)
                {
                    return Res_UploadFile.Error(ex.ToString());
                }
            }
            else
            {
                return Res_UploadFile.Error(response.StatusCode.ToString());
            }
        }

        /// <summary>
        /// 开始上传大文件分块
        /// </summary>
        /// <param name="chunkStart"></param>
        /// <returns></returns>
        public static (bool, string) UploadChunkStart(string baseUrl, FileChunkStart chunkStart)
        {
            var url = baseUrl.TrimEnd('/') + "/T2ACore/UploadFile/UploadChunkDirectStart";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);

            request.AddHeader("Content-Type", "application/json");
            request.AddCookie("tp_token", FunCommon.ReadToken());
            request.AddParameter("application/json", chunkStart,
                RestSharp.ParameterType.RequestBody);

            var response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    var res = JsonConvert.DeserializeObject<TPResponse<string>>(response.Content);
                    return (true, res.Result);
                }
                catch (Exception ex)
                {
                    return (false, ex.ToString());
                }
            }
            else
            {
                return (false, response.StatusCode.ToString());
            }

        }

        /// <summary>
        /// 上传文件分块
        /// </summary>
        /// <param name="chunk">文件分块</param>
        /// <returns></returns>
        public static (bool, string) UploadChunk(string baseUrl, FileChunk chunk)
        {
            var url = baseUrl.TrimEnd('/') + "/T2ACore/UploadFile/UploadChunkDirect";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);

            request.AddHeader("Content-Type", "application/json");
            request.AddCookie("tp_token", FunCommon.ReadToken());
            request.AddParameter("application/json", chunk,
                RestSharp.ParameterType.RequestBody);

            var response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    var res = JsonConvert.DeserializeObject<TPResponse<bool>>(response.Content);
                    return (res.Result, "OK");
                }
                catch (Exception ex)
                {
                    return (false, ex.ToString());
                }
            }
            else
            {
                return (false, response.StatusCode.ToString());
            }
        }

        /// <summary>
        /// 分块传输完成
        /// </summary>
        /// <param name="chunkFinish">分块完成信息</param>
        /// <returns></returns>
        public static Res_UploadFile UploadChunkEnd(string baseUrl, FileChunkFinish chunkFinish)
        {
            var url = baseUrl.TrimEnd('/') + "/T2ACore/UploadFile/UploadChunkDirectEnd";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);

            request.AddHeader("Content-Type", "application/json");
            request.AddCookie("tp_token", FunCommon.ReadToken());
            request.AddParameter("application/json", chunkFinish,
                RestSharp.ParameterType.RequestBody);

            var response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    var res = JsonConvert.DeserializeObject<TPResponse<Res_UploadFile>>(response.Content);
                    return res.Result;
                }
                catch (Exception ex)
                {
                    return Res_UploadFile.Error(ex.ToString());
                }
            }
            else
            {
                return Res_UploadFile.Error(response.StatusCode.ToString());
            }
        }

    }

}
