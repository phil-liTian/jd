using CustomConsole.Util;
using Mc.ClientUser.Enum;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity.Mall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class ImportUserConsumeData
    {

        public static async System.Threading.Tasks.Task ImportUserConsumeDataList()
        {
            Console.WriteLine("--------------- 导入 开始------------");

            var importList = new List<SubMQConsumeBonus>();
            // 读取 消费积分信息
            using (StreamReader sr = new StreamReader(@"D:\penghaiqing3\Desktop\ConsBonusHistory_11453_20230113\ConsBonusHistory_11453_20230113.csv"))
            {
                string str = "";
                while (!string.IsNullOrEmpty(str = sr.ReadLine()))
                {
                    if (str.Contains("_id"))
                    {
                        continue;
                    }
                    var splitDatas = str.Split(',');
                    var updateTime = DateTime.Parse(splitDatas[44]);
                    if(updateTime >= new DateTime(2023,1,10,13,54,0))
                    {
                        continue;
                    }
                    var mqData = new SubMQConsumeBonus {
                        MallType = "IAPMAIConsumeBonus",
                        MallID = long.Parse(splitDatas[1]),
                        ShopID = long.Parse(splitDatas[3]),
                        ShopName = splitDatas[4],
                        ShopCode = splitDatas[5],
                        UserID = long.Parse(splitDatas[6]),
                        UserName = splitDatas[7],
                        Amount = double.Parse(splitDatas[13]),
                        TradeID = splitDatas[22],
                        TradeNo = splitDatas[23],
                        TradeSerialNo = splitDatas[24],
                        DeviceID = splitDatas[25],
                        TradeTime = DateTime.Parse(splitDatas[26]),
                        ConsBonusOrigin = (ConsBonusOrigin)int.Parse(splitDatas[27]),
                        Other = splitDatas[44]// 更新时间
                    };
                    importList.Add(mqData);
                }
                sr.Close();
                sr.Dispose();
            }

            // 读取 照片信息
            var idx = 1;
            using (StreamReader sr = new StreamReader(@"D:\penghaiqing3\Desktop\Consume_20230117\Consume_20230117.csv"))
            {
                string str = "";
                while (!string.IsNullOrEmpty(str = sr.ReadLine()))
                {
                    if (str.Contains("TradeID"))
                    {
                        continue;
                    }
                    var splitDatas = str.Split(',');
                    var data = importList.FirstOrDefault(e => e.TradeID == splitDatas[1]);
                    Console.WriteLine($"数据读取中---{idx++}");
                    if(data == null)
                    {
                        continue;
                    }
                    data.ConsumePhotoList = new List<string>();
                    if (splitDatas.Length >= 28)
                    {
                        for (int i = 27; i < splitDatas.Length; i++)
                        {
                            if (!string.IsNullOrEmpty(splitDatas[i]))
                            {

                                if(splitDatas[i] == "1"&& splitDatas[i-1].Length>10)
                                {
                                    var relp = "https://i1.mallcoo.cn/sp_mall/" + splitDatas[i-1].Replace("sp_mall", "").Replace("/", "");
                                    data.ConsumePhotoList.Add(relp);
                                }
                                else
                                {
                                    var relp = "https://i1.mallcoo.cn/sp_mall/" + splitDatas[i].Replace("sp_mall", "").Replace("/", "");
                                    data.ConsumePhotoList.Add(relp);
                                }

                            }
                        }
                    }
                }
            }
            foreach (var consume in importList)
            {
                Console.WriteLine($"数据导入中---{consume.TradeID}，{consume.Amount}，{consume.Mobile}，{consume.UserID}");
                if (consume.TradeID != "comsume_938322")
                    await Mc.Custom.Client.APIClient.GetInstance.ConsumeBonus(consume);
            }
            Console.WriteLine("--------------- 导入 结束--------------");
        }
    }
}
