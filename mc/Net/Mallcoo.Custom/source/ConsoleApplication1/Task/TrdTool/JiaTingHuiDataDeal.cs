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

namespace CustomConsole.Task.TrdTool
{
    public class JiaTingHuiDataDeal
    {
        private static List<string> coupons = new List<string>();

        public static async Task<string> Invoke()
        {
            var filePath = @"D:\penghaiqing3\Desktop\UpdateCoupon工作簿3.xlsx";

            Console.WriteLine("--------------- 导入 开始------------");

            var sheetName = "Sheet1";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);
            Console.WriteLine($"待执行{dataTable.Rows.Count}");
            foreach (DataRow fields in dataTable.Rows)
            {
                var param = new MQSendCouponRequest
                {
                    MallID = 12949,
                    Type = 5,
                    CardVoucherRuleID = long.Parse(fields[0].ToString()),
                    Name = fields[2].ToString(),
                    RuleNo = fields[1].ToString(),
                    UserID = long.Parse(fields[4].ToString()),
                    VCode = fields[3].ToString()
                };
                var inputP = new
                {
                    MallID = 1,
                    Method = "JTHSendCoupon",
                    Mode = 0,
                    ValueArgs = new List<string> {
                        param.VCode, 
                        param.CardVoucherRuleID.ToString(),
                        param.UserID.ToString(), 
                        param.RuleNo,
                        param.Name
                    }
                };
                var str = JsonConvert.SerializeObject(inputP);
                var ret = await InvokeMPApi(inputP);
                Console.WriteLine(ret);
            }
            Console.WriteLine("执行结束");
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
