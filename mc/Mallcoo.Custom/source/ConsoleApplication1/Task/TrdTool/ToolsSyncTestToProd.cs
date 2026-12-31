using CustomConsole.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class ToolsSyncTestToProd
    {
        public static async System.Threading.Tasks.Task SyncMethods()
        {
            var searchParam = new
            {
                ProviderId = 173,
                pageInfo = new
                {
                    PageIndex = 1,
                    PageSize = 100,
                }
            };
            // 查询
            var responseText = await InvokeTestMPApi(searchParam, "https://mp-t.mallcoo.cn/api/customtools/InterfaceTemplate/GetInterfaceTemplates");
            var res = JsonConvert.DeserializeObject<MpBaseResponse<List<MallOpenServiceMd>>>(responseText);
            if (res.m == 1 && res.d != null && res.d.Count > 0)
            {
                foreach (var md in res.d)
                {
                    // 查询单个接口
                    var methodTxt = await InvokeTestMPApi(new { ID= md.ID }, "https://mp-t.mallcoo.cn/api/customtools/InterfaceTemplate/GetInterfaceTemplate");
                    var method = JsonConvert.DeserializeObject<MpBaseResponse<dynamic>>(methodTxt);
                    method.d.ID = 0;
                    method.d.ServiceProviderID = 113;
                    // 保存
                    await InvokeMPApi(method.d, "https://mp.mallcoo.cn/api/customtools/InterfaceTemplate/SaveOrUpdate");
                }
            }
        }

        private static async Task<string> InvokeMPApi(object param,string url)
        {
            // 导入
            HttpWebRequest httpWebRequest = WebRequest.Create(url) as HttpWebRequest;
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json";
            // cookie
            CookieContainer cc = new CookieContainer();
            System.Net.Cookie mpsession = new System.Net.Cookie("mp_session",
                "473F2DC5BACB544BC5693FCDBFE66186C1F57DF369614465613398B7C7D1EC60F21149C3A7347EFD81C0A67038573C2DF760B5A5989E6BF1");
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

        private static async Task<string> InvokeTestMPApi(object param, string url)
        {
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
