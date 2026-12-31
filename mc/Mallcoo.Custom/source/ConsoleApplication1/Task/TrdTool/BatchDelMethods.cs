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
    /// <summary>
    /// 批量删除接口
    /// </summary>
    public class BatchDelMethods
    {
        public static async System.Threading.Tasks.Task BatchDel()
        {
            foreach (var mallDt in BaseDataDict.mallDict)
            {
                await Console.Out.WriteLineAsync($"开始删除{mallDt.Item1}-{mallDt.Item3}商场的CRM接口");
                // 查询
                var responseText = await InvokeTestMPApi(new { }, "https://3rdapi.mp.mallcoo.cn/Data/GetConfig?mid=" + mallDt.Item1);
                var res = JsonConvert.DeserializeObject<MpBaseResponse<List<HttpMessageMd>>>(responseText);
                if (res.m == 1 && res.d != null && res.d.Count > 0)
                {
                    foreach (var md in res.d)
                    {
                        // 删除单个接口，只删除供应商为猫酷CRM(V3)的
                        if (!string.IsNullOrEmpty(md.Supplier) && md.Supplier.Contains("猫酷CRM"))
                        {
                            // 删除操作
                            var methodTxt = await InvokeTestMPApi(new { }, "https://3rdapi.mp-t.mallcoo.cn/HttpMessage/DeleteHttpMessage/" + md.ID);
                            await Console.Out.WriteLineAsync(methodTxt);
                        }
                    }
                }
                await Console.Out.WriteLineAsync($"删除{mallDt.Item1}-{mallDt.Item3}商场的CRM接口完成");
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
            url = url.ToLower().Replace(".mp.mallcoo", ".mp-t.mallcoo");

            // 导入
            HttpWebRequest httpWebRequest = WebRequest.Create(url) as HttpWebRequest;
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json";
            // cookie
            CookieContainer cc = new CookieContainer();
            System.Net.Cookie mpsession = new System.Net.Cookie("mp_session",
                "92543C38E0CCE134AFFED802102B9E3AA28AB56A87449B766CF373BC7CF67A9224F63B9AF94ADDF4608FDDAB1181AF4283885E08FAAA2FE3");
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
