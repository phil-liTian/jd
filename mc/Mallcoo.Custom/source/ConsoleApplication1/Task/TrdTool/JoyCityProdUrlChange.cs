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
    public class JoyCityProdUrlChange
    {
        private static List<long> mallIds = new List<long> { 10027, 10023, 10024, 10025, 10026, 10050, 10028, 10029, 10064, 10201, 10669, 10895, 10911, 12575, 12596, 12988, 12987, 12986, 12985, 12984, 12983, 12830, 12812, 12790, 12786, 12631, 12353, 12291, 13030, 13031, 13032, 13033, 12289, 11999, 12787, 11843, 11657, 11403 };

        private static Dictionary<long, string> serverHosts = new Dictionary<long, string>(); 
        private static Dictionary<string,string> serverConfigs = new Dictionary<string,string>();

        public static async System.Threading.Tasks.Task getCrmServerHost(long mallId)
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
            var responseText = await InvokeMPApi(searchParam, "https://mp.mallcoo.cn/api/customtools/MallInterface/GetHttpMessageList");
            var res = JsonConvert.DeserializeObject<MpBaseResponse<List<HttpMessageMd>>>(responseText);
            if (res.m == 1 && res.d != null && res.d.Count > 0)
            {
                Console.WriteLine($"当前操作-{mallId}");
                foreach (var md in res.d)
                {
                    if (md.Url.Contains("open.joycity.mobi") && !serverHosts.ContainsKey(mallId))
                    {
                        serverHosts.Add(mallId, md.Method);
                        continue;
                    }
                    if(md.Url.ToLower().StartsWith("httpconfig-"))
                    {
                        var serverConfig = md.Url.Split('/')[0];
                        if (!serverConfigs.ContainsKey(serverConfig))
                        {
                            var address = await getServerHostAddress(serverConfig.Split('-')[1]);
                            if (!string.IsNullOrEmpty(address) && address.ToLower().Contains("open.joycity.mobi"))
                            {
                                serverConfigs.Add(serverConfig, address);
                            }
                        }
                    }
                }
            }
        }

        public static async Task<string> getServerHostAddress(string serverHost)
        {
            var searchParam = new
            {
                Name = serverHost,
                PageInfo = new
                {
                    pageIndex = 1,
                    pageSize = 100,
                }
            };
            // 查询
            var responseText = await InvokeMPApi(searchParam, "https://mp.mallcoo.cn/api/customtools/MallInterface/httpConfigList");
            var res = JsonConvert.DeserializeObject<MpBaseResponse<List<HttpConfigMd>>>(responseText);
            if (res.m == 1 && res.d != null && res.d.Count > 0)
            {
                foreach (var md in res.d)
                {
                    if (md.Name == serverHost)
                    {
                        return md.ProdcutValue;
                    }
                }
            }
            return null;
        }


        public static async System.Threading.Tasks.Task CalcServerHost()
        {
            foreach(var mid in mallIds)
            {
                await getCrmServerHost(mid);
            }
            foreach (var host in serverHosts)
            {
                Console.WriteLine($"{host.Key}--{host.Value}");
            }

            foreach (var hostCnf in serverConfigs)
            {
                // 更改地址
                Console.WriteLine($"{hostCnf.Key}--{hostCnf.Value}");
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
