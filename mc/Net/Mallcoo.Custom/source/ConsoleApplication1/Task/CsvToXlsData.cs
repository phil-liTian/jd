using CustomConsole.Util;
using CustomConsole.Util.Client;
using MallCoo.CustomApi.Helper.MPUser.ContractModel;
using Mc.ClientUser.Enum;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity.Mall;
using Mc.Custom.Entity.ShoppingMall;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace CustomConsole
{
    public class CsvToXlsData
    {

        public static async System.Threading.Tasks.Task Convert()
        {
            Console.WriteLine("--------------- 导入 开始------------");

            DataTable dt = new DataTable();
            dt.Columns.Add("MallID", typeof(string));
            dt.Columns.Add("所属广场名称", typeof(string));
            dt.Columns.Add("券模板id", typeof(string));
            dt.Columns.Add("券名称", typeof(string));
            dt.Columns.Add("券类型", typeof(string));
            dt.Columns.Add("创建人", typeof(string));
            dt.Columns.Add("创建时间", typeof(string));
            dt.Columns.Add("商户购买/领取库存数量", typeof(string));
            dt.Columns.Add("商户购买单价", typeof(string));
            dt.Columns.Add("猫管家券投放ID", typeof(string));
            dt.Columns.Add("券投放ID", typeof(string));

            // 读取 消费积分信息
            using (StreamReader sr = new StreamReader(@"D:\penghaiqing3\Desktop\CouponOrder\CouponOrder.csv"))
            {
                string str = "";
                while (!string.IsNullOrEmpty(str = sr.ReadLine()))
                {
                    if (str.Contains("MallID"))
                    {
                        continue;
                    }
                    var splitDatas = str.Split(',');
                    var sp = 2;
                    if (splitDatas.Length != 17)
                    {
                        for (int i = 2; i < splitDatas.Length; i++)
                        {
                            if (splitDatas[i].Contains("\"\"ID\"\""))
                            {
                                sp = i;
                                break;
                            }
                        }
                    }


                    if ((splitDatas.Length - (sp - 2)) != 17)
                        await Console.Out.WriteLineAsync("长度" + splitDatas.Length);
                    DataRow dr = dt.NewRow();

                    dr["MallID"] = splitDatas[0];
                    var rids = splitDatas[sp].Replace("\"\"", "_").Split('_');
                    dr["券模板id"] = rids[rids.Length - 2];
                    var rtps = splitDatas[sp + 2].Replace("\"\"", "_").Split('_');
                    dr["券类型"] = rtps[rtps.Length - 2];
                    var rns = splitDatas[sp + 4].Replace("\"\"", "_").Split('_');
                    dr["券名称"] = rns[rns.Length - 2];
                    var rcs = splitDatas[sp + 5].Replace("\"\"", "_").Split('_');
                    dr["猫管家券投放ID"] = rcs[rcs.Length - 2];
                    var ccs = splitDatas[sp + 6].Replace("\"\"", "_").Split('_');
                    dr["券投放ID"] = ccs[ccs.Length - 2];
                    dr["所属广场名称"] = GetMallName(long.Parse(splitDatas[0])); 
                    dr["创建人"] = splitDatas[sp + 9];
                    dr["创建时间"] = DateTime.Parse(splitDatas[sp + 13]).ToString("yyyy-MM-dd HH:mm:ss");
                    dr["商户购买/领取库存数量"] = splitDatas[sp + 12];
                    dr["商户购买单价"] = splitDatas[sp + 14];
                    dt.Rows.Add(dr);
                }
                sr.Close();
                sr.Dispose();
            }

            var memoryStream = dt.ExportExcel();
            var filename = string.Format("商户购买_领取库存数量_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
            string path = AppDomain.CurrentDomain.BaseDirectory + "//CouponOrder";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            path = path + "//" + filename;
            using (MemoryStream stream = new MemoryStream(memoryStream.ToArray()))
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    stream.WriteTo(fileStream);
                }
            }

            Console.WriteLine("--------------- 导入 结束--------------");
        }

        public static async System.Threading.Tasks.Task Convert2()
        {
            Console.WriteLine("--------------- 导入 开始------------");

            DataTable dt = new DataTable();
            dt.Columns.Add("MallID", typeof(string));
            dt.Columns.Add("所属广场名称", typeof(string));

            dt.Columns.Add("券模板id", typeof(string));
            dt.Columns.Add("券名称", typeof(string));
            dt.Columns.Add("券类型", typeof(string));
            dt.Columns.Add("创建人", typeof(string));
            dt.Columns.Add("创建时间", typeof(string));

            dt.Columns.Add("档期方案id", typeof(string));
            dt.Columns.Add("档期方案名称", typeof(string));
            dt.Columns.Add("商户活动 id", typeof(string));
            dt.Columns.Add("商户活动名称", typeof(string));
            dt.Columns.Add("爆发期", typeof(string));

            var table = ExcelHelper.ExcelToDataTable("Sheet1", @"D:\penghaiqing3\Desktop\MarketingProductRelatedCoupon\MarketingProductRelatedCoupon3.xlsx");
            var cidx = 0;
            foreach (DataRow row in table.Rows)
            {
                DataRow dr = dt.NewRow();

                dr["MallID"] = row[6].ToString();
                dr["所属广场名称"] = GetMallName(long.Parse(row[6].ToString()));
                var couponItems = row[0].ToString().Split(',');
                var rids = couponItems[0].Replace("\"", "_").Split('_');
                dr["券模板id"] = rids[rids.Length - 2];
                var rns = couponItems[2].Replace("\"", "_").Split('_');
                dr["券名称"] = rns[rns.Length - 2];
                var tns = couponItems[couponItems.Length-1].Replace("\"", "_").Split('_');
                dr["券类型"] = tns[tns.Length - 2];
                dr["创建人"] = row[7];
                dr["创建时间"] = DateTime.Parse(row[8].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                dr["档期方案id"] = row[1];
                dr["档期方案名称"] = row[2];
                dr["商户活动 id"] = row[3];
                dr["商户活动名称"] = row[4];
                dr["爆发期"] = row[5];
                dt.Rows.Add(dr);
                await Console.Out.WriteLineAsync($"当前{++cidx}行");
            }
            var memoryStream = dt.ExportExcel();

            Console.WriteLine("--------------- 导入 结束--------------");
        }

        static Dictionary<long, string> mallNames = new Dictionary<long, string>();

        public static string GetMallName(long mallid)
        {
            if(mallNames.ContainsKey(mallid))
            {
                return mallNames[mallid];
            }
            // 导入
            HttpWebRequest httpWebRequest = WebRequest.Create("https://m.mallcoo.cn/api/home/Mall/Get") as HttpWebRequest;
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json";
            // request
            byte[] data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new
            {
                ID = mallid
            }));
            httpWebRequest.ContentLength = data.Length;
            Stream requestStream = httpWebRequest.GetRequestStream();
            requestStream.Write(data, 0, data.Length);
            requestStream.Close();
            // response
            HttpWebResponse response = httpWebRequest.GetResponse() as HttpWebResponse;
            using (var streamReader = new StreamReader(response.GetResponseStream()))
            {
                var responseText = streamReader.ReadToEnd();
                var mallResult = JsonConvert.DeserializeObject<MallRes>(responseText);
                var mallname =  mallResult.d?.Name??"";
                mallNames.Add(mallid, mallname);
                return mallname;
            }
        }
    }


    public class MallRes
    {
        public int m { get; set; }
        public DMall d { get; set; }
    }

    public class DMall
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

}
