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
    public class JoyCityChangeMethod
    {
        private static List<long> mallIds = new List<long> { 10027, 10023, 10024, 10025, 10026, 10050, 10028, 10029, 10064, 10201, 10669, 10895, 10911, 12575, 12596, 12988, 12987, 12986, 12985, 12984, 12983, 12830, 12812, 12790, 12786, 12631, 12353, 12291, 13030, 13031, 13032, 13033, 12289, 11999, 12787, 11843, 11657, 11403 };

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

                    if (md.Method == "ExchangeGift")
                    {
                        await changeSingleMethod(md.ID,2);
                    }

                    //if (md.Method== "QrCodeBonus")
                    //{
                    //    await changeTimeoutMethod(md.ID);
                    //}
                    //else if(md.Method == "PhotoBonus")
                    //{
                    //    await changeTimeoutMethod(md.ID);
                    //}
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
            if(append == 0 && !webServiceTemplate.Contains("refId"))// QrCodeBonus
            {
                webServiceTemplate += "&refId={5}";
                InterfaceArgs.Add(new
                {
                    Name = "",
                    SearchKey = "None",
                    Value = "",
                    Encoding = "",
                    PlaceHolder = "5",
                    Type = 0,
                    AutoProd = false
                });
            }
            else if(append == 1 && !webServiceTemplate.Contains("refId"))
            {
                webServiceTemplate += "&refId={10}";
                InterfaceArgs.Add(new
                {
                    Name = "",
                    SearchKey = "None",
                    Value = "",
                    Encoding = "",
                    PlaceHolder = "10",
                    Type = 0,
                    AutoProd = false
                });
            }
            else if (append == 2 && !webServiceTemplate.Contains("requestNo"))
            {
                webServiceTemplate += "&requestNo={8}";
                InterfaceArgs.Add(new
                {
                    Name = "",
                    SearchKey = "None",
                    Value = "",
                    Encoding = "",
                    PlaceHolder = "8",
                    Type = 0,
                    AutoProd = false
                });
            }
            else
            {
                return "";
            }
            data["WebServiceTemplate"] = webServiceTemplate;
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
