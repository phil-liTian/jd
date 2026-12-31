using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CustomConsole.Util.Client;
using CustomConsole.Util;
using MallCoo.CustomApi.Helper.MPUser.ContractModel;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using CustomConsole.Model;

namespace CustomConsole.Task.TrdTool
{
    public class SuNingDataDeal

    {

        public static async Task<string> Invoke()
        {
            var filePath = @"D:\penghaiqing3\Desktop\bonuschange\bonuschange.txt";

            Console.WriteLine("--------------- 导入 开始------------");

            var snCount = 0;
            // 读取 消费积分信息
            using (StreamReader sr = new StreamReader(filePath))
            {
                string str = "";
                while (!string.IsNullOrEmpty(str = sr.ReadLine()))
                {
                    var change = JsonConvert.DeserializeObject<MQUserBonusChangeModel>(str);
                    if (change.MallID == 12838)
                    {
                        snCount++;
                        Console.WriteLine("苏宁数量=" + snCount);
                        var inputP = new
                        {
                            MallID = 1,
                            Method = "SNBonusChangeDeal",
                            Mode = 0,
                            ValueArgs = new List<string> {
                                change.AfterBonus.ToString(),
                                change.CreateTime,
                                change.BusinessSourceID+"",
                                change.CardNo,
                                change.Desc,
                                change.BusinessSourceData,
                                change.BonusAction+"",
                                change.CardTypeID+"",
                                change.UserID+"",
                                change.GetBonus+"",
                                change.EventID,
                                change.RefID
                            }
                        };
                        var ret = await InvokeMPApi(inputP);
                        Console.WriteLine(ret);
                    }

                }
            }
            return "";
        }

        private static async Task<string> InvokeMPApi(object param, string url= "api/customtools/MallInterface/Any")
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
                    "BBA3AE62729A443076F8A802FE3BAD5AAB8DD0695C1799A749B25CF335B8C35872833472EC9A950A90EFFC2C5335074E7D76CC2DA97CBF55");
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

    }
}
