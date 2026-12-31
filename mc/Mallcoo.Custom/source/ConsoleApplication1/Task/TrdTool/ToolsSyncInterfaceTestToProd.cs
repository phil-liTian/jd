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
    public class ToolsSyncInterfaceTestToProd
    {

        private static Dictionary<long, string> _mallShips = new Dictionary<long, string> {{10431,"5"},
                    {10724,"6"},
                    {11027,"3"},
                    {11031,"2"},
                    {11033,"14"},
                    {11113,"10"},
                    {11187,"11"},
                    {11217,"7"},
                    {11240,"15"},
                    {11405,"12"},
                    {11701,"13"},
                    {11990,"17"},
                    {11992,"9"},
                    {11994,"4"},
                    {11996,"8"},
                    {12065,"16"},
                    {12072,"19"},
                    {12073,"21"},
                    {12074,"20"},
                    {12075,"22"},
                    {12080,"18"},
                    {12140,"28"},
                    {12141,"29"},
                    {12147,"30"},
                    {12225,"31"},
                    {12226,"32"},
                    {12270,"33"},
                    {12350,"34"},
                    {12373,"35"},
                    {12414,"36"},
                    {12415,"37"},
                    {12447,"38"},
                    {12515,"39"},
                    {12616,"40"},
                    {12649,"41"},
                    {12653,"42"},
                    {12654,"43"},
                    {12655,"44"},
                    {12792,"45"},
                    {12795,"46"},
                    {12797,"47"},
                    {11026,"50"},
                    {12909,"48"},
                    {12994,"52"} };

        public static async System.Threading.Tasks.Task SyncMallMethods(long mallId)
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
            var responseText = await InvokeTestMPApi(searchParam, "https://mp.mallcoo.cn/api/customtools/MallInterface/GetHttpMessageList");
            var res = JsonConvert.DeserializeObject<MpBaseResponse<List<HttpMessageMd>>>(responseText);
            if (res.m == 1 && res.d != null && res.d.Count > 0)
            {
                foreach (var md in res.d)
                {
                    // 查询单个接口
                    var methodTxt = await InvokeTestMPApi(new { ID= md.ID }, "https://mp.mallcoo.cn/api/customtools/MallInterface/getMessageConfigById");
                    var method = JsonConvert.DeserializeObject<MpBaseResponse<dynamic>>(methodTxt);
                    method.d.ID = null;
                    // 保存
                    await InvokeMPApi(method.d, "https://mp-crm.grandjoy.com/api/customtools/MallInterface/Update");
                }
            }
        }


        public static async System.Threading.Tasks.Task SyncGroupMallRelation()
        {
            foreach(var md in _mallShips)
            {
                var mallid = md.Key;
                var thirdCode = md.Value;
                var searchParam = new
                {
                    Group = "ZhaoShangGroup",
                    ID = 0,
                    MallID = mallid,
                    ThirdMallID = thirdCode
                };
                // 查询
                 await InvokeMPApi(searchParam, "https://mp.mallcoo.cn/api/customtools/GroupSetting/SaveGroupMallSetting");
            }
        }

        private static async Task<string> InvokeMPApi(object param,string url)
        {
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
                    "7D93C4411BFC738130F82EC3E5A9C1718C365B0DC3845D337D0EE94F3E3B50233FB6E3F732C9A119E811F3E1FD2ABA9A8FAFE35A930E2636");
                mpsession.Domain = ".mp-crm.grandjoy.com";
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
            catch (Exception ex) { 
                var x = ex.Message;
            }
            return "";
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
    }
}
