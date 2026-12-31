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
    public class ChangeGroupMallShip
    {
        public static async System.Threading.Tasks.Task ChangeShip()
        {
            foreach (var mallDt in BaseDataDict.mallDict)
            {
                var searchParam = new
                {
                    MallID = mallDt.Item1,
                    Group = "XinChengGroup",
                    ThirdMallID = mallDt.Item2
                };
                // 查询
                var responseText = await InvokeTestMPApi(searchParam, "https://3rdapi.mp.mallcoo.cn/GroupMallSetting/GroupMallSettingAddOrEdit");
                await Console.Out.WriteLineAsync(responseText);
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
