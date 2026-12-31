using CustomConsole.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class HeLongChangeMethod
    {
        private static List<long> mallIds = new List<long> { 13159 };

        public static async System.Threading.Tasks.Task ChangeMethods()
        {
            foreach (var mid in mallIds)
            {
                await changeMallMethod(mid);
            }
        }

        private static async System.Threading.Tasks.Task changeMallMethod(long mallId)
        {
            var searchParam = new
            {
                MallID = mallId,
                PageInfo = new
                {
                    pageIndex = 1,
                    pageSize = 100,
                }
            };
            // 查询
            var responseText = await InvokeMPApi(searchParam, "api/customtools/MallInterface/GetHttpMessageList");
            var res = JsonConvert.DeserializeObject<MpBaseResponse<List<HttpMessageMd>>>(responseText);
            if (res.m == 1 && res.d != null && res.d.Count > 0)
            {
                Console.WriteLine($"当前操作-{mallId}");
                foreach (var md in res.d)
                {
                    //执行
                        //await changeSingleMethod(md.ID,2);
                }
            }
        }

        private static async Task<string> changeTimeoutMethod(string id)
        {
            // 查询单个接口
            var methodTxt = await InvokeMPApi(new { ID = id }, "api/customtools/MallInterface/getMessageConfigById");
            var method = JsonConvert.DeserializeObject<MpBaseResponse<ExpandoObject>>(methodTxt);
            var data = (IDictionary<string, object>)method.d;
            
            data["TimeOut"] = 5;
            Console.WriteLine(JsonConvert.SerializeObject(data));

            // 保存
            await InvokeMPApi(data, "api/customtools/MallInterface/Update");
            return "";
        }

        private static async Task<string> changeSingleMethod(string id,int append=0)
        {
            // 查询单个接口
            var methodTxt = await InvokeMPApi(new { ID = id }, "api/customtools/MallInterface/getMessageConfigById");
            var method = JsonConvert.DeserializeObject<MpBaseResponse<ExpandoObject>>(methodTxt);
            var data = (IDictionary<string, object>)method.d;
            string webServiceTemplate = data["WebServiceTemplate"].ToString();
            List<object> InterfaceArgs = data["InterfaceArgs"] as List<object>;

            // 新增逻辑：遍历 InterfaceArgs，将 Name 为 "httpconfig-DlhlgcMallIdDemo" 改为 "httpconfig-HzhlgcMallIdDemo"
            for (int i = 0; i < InterfaceArgs.Count; i++)
            {
                // 由于 InterfaceArgs 是 List<object>，需要使用动态类型或反射来访问和修改属性
                dynamic item = InterfaceArgs[i];
                if (item.Name == "httpconfig-DlhlgcMallId")
                {
                    // 创建一个新对象，因为原对象可能是匿名类型且不可变
                    InterfaceArgs[i] = new
                    {
                        Name = "httpconfig-HzhlgcMallId",
                        SearchKey = item.SearchKey,
                        Value = item.Value,
                        Encoding = item.Encoding,
                        PlaceHolder = item.PlaceHolder,
                        Type = item.Type,
                        AutoProd = item.AutoProd
                    };
                }
            }
            data["InterfaceArgs"] = InterfaceArgs;
            Console.WriteLine(JsonConvert.SerializeObject(data));
            
            // 保存
            await InvokeMPApi(data, "api/customtools/MallInterface/Update");
            return "";
        }

        private static async Task<string> InvokeMPApi(object param, string url)
        {
            url = "https://mp.mallcoo.cn/" + url;
            // 导入
            try
            {
                HttpWebRequest httpWebRequest = WebRequest.Create(url) as HttpWebRequest;
                httpWebRequest.Method = "POST";
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";
                // cookie
                CookieContainer cc = new CookieContainer();
                System.Net.Cookie mpsession = new System.Net.Cookie("mp_session",
                    "2607F1DEFA52A41E6CD9F36A3C85CBDC163E038DC280DF9EB86AA1B265941810AE5B079D857FD2C793C476A2267799A204BB20830226EA74");
                mpsession.Domain = ".mp.mallcoo.cn";
                cc.Add(mpsession);
                httpWebRequest.CookieContainer = cc;

                // request
                byte[] data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
                httpWebRequest.ContentLength = data.Length;
                Stream requestStream = httpWebRequest.GetRequestStream();
                requestStream.Write(data, 0, data.Length);
                requestStream.Close();
                // response
                HttpWebResponse response = httpWebRequest.GetResponse() as HttpWebResponse;
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    return await streamReader.ReadToEndAsync();
                }
            }
            catch (Exception ex)
            {
                var x = ex.Message;
            }
            return "";
        }

        private static async Task<string> InvokeTestMPApi(object param, string url)
        {
            url = "https://mp-t.mallcoo.cn/" + url;
            // 导入
            HttpWebRequest httpWebRequest = WebRequest.Create(url) as HttpWebRequest;
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json";
            // cookie
            CookieContainer cc = new CookieContainer();
            System.Net.Cookie mpsession = new System.Net.Cookie("mp_session",
                "A67C25B0EE701FD679A514ED4698A896ED5CC51937F1EDEB333ED29B5A5A02A4F10D26B7305B265B6D986A2FF270DC5B8B65B1FB5C500217");
            mpsession.Domain = ".mp-t.mallcoo.cn";
            cc.Add(mpsession);
            httpWebRequest.CookieContainer = cc;

            // request
            byte[] data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
            httpWebRequest.ContentLength = data.Length;
            Stream requestStream = httpWebRequest.GetRequestStream();
            requestStream.Write(data, 0, data.Length);
            requestStream.Close();
            // response
            HttpWebResponse response = httpWebRequest.GetResponse() as HttpWebResponse;
            using (var streamReader = new StreamReader(response.GetResponseStream()))
            {
                return await streamReader.ReadToEndAsync();
            }
        }
    }
}
