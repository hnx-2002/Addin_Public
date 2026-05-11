using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TPModel_gltf;

namespace Flow2LayoutAdminClient
{
    internal class FunHttpGlb
    {
        /// <summary>
        /// 导出glb文件
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static (bool, string, byte[]) TransformGLB(
            string baseUrl, RootModel_gltf model)
        {
            try
            {
                var bodyData = JsonConvert.SerializeObject(model).Compress();
                var jo = new JObject();
                jo["data"] = bodyData;
                //jo["code"] = Config.Code;
                //jo["secret"] = Config.Secret;

                var url = baseUrl.TrimEnd('/') + "/Flow2Layout/Model01_rfa/TransformGLB";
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
                    return (true, "OK", response.RawBytes);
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

    }
}
