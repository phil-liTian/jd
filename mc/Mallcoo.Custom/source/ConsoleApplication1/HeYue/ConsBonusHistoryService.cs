using CustomConsole.HeYue.DB;
using CustomConsole.HeYue.DB.Entity;
using CustomConsole.Util;
using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.HeYue
{

    public class ConsBonusHistoryService
    {
        static UserCenterUtilRepository<ConsBonusHistory> consBonusHistoryRepository => RepositoryContainer.Resolve<UserCenterUtilRepository<ConsBonusHistory>>();
        public static async System.Threading.Tasks.Task consBonusHistoryImport(long mallId, long? userId)
        {
            int pageSize = 100;
            bool hasBreak = false;
            long id = 0;
            int pageIndex = 1;
            int index = 1;
            string logFilePath = $"log/{mallId}_{(userId.HasValue ? userId.Value.ToString() : "All")}_ConsBonusHistory_log.txt"; // 日志文件的路径
                                                                                                                             // 创建一个StreamWriter对象，用于写入日志文件
            var requestUri = "https://m.mallcoo.cn/api/hetang/HeYue/BrushConsBonusHistory";
            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                do
                {

                    var filter = Builders<ConsBonusHistory>.Filter.Where(x => x.ID > id && x.MallID == mallId);
                    if (userId.HasValue)
                    {
                        filter = Builders<ConsBonusHistory>.Filter.And(filter, Builders<ConsBonusHistory>.Filter.Where(x => x.UserID == userId));
                    }
                    var list = await consBonusHistoryRepository.GetListAsync(filter: filter, sort: Builders<ConsBonusHistory>.Sort.Ascending(x => x.ID), limit: pageSize);
                    if (list == null)
                    {
                        list = new List<ConsBonusHistory>();
                    }
                    if (list.Count < pageSize)
                    {
                        hasBreak = true;
                    }
                    writer.WriteLine($"第{pageIndex}页，共{list.Count}数据");
                    Console.WriteLine($"第{pageIndex}页，共{list.Count}数据");
                    foreach (var item in list)
                    {
                        id = item.ID;
                        var requestBody = new
                        {
                            MallID = item.MallID,
                            UserID = item.UserID,
                            Bonus = item.Bonus,
                            TradeID = item.TradeID,
                            Amount = item.Amount,
                            TradeSerialNo = item.TradeSerialNo,
                            ShopID = item.ShopID,
                            ShopName = item.ShopName,
                            TradeTime = item.TradeTime,
                            CreateTime = item.CreateTime
                        };
                        var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(requestBody);
                        try
                        {
                            var res = HttpMonitor.InvokeSync(requestUri, requestStr);
                            if (!res.Contains("\"m\":1") || !res.Contains("\"bizCode\":1")) { 
                                writer.WriteLine($"第{index}条数据:{requestStr};返回:{res};时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                            }
                            Console.WriteLine($"第{index}条数据:{requestStr};返回:{res}");
                        }
                        catch (Exception ex)
                        {
                            writer.WriteLine($"第{index}条数据:{requestStr};异常:{ex.Message};时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                            Console.WriteLine($"第{index}条数据:{requestStr};异常:{ex.Message}");
                        }
                        finally {
                            index++;
                        }
                       

                    }
                    pageIndex++;

                } while (!hasBreak);
            }
        }
    }
}
