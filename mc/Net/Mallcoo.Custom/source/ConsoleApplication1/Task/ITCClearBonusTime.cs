using CustomConsole.Util;
using Mc.Custom.ClientApp.Repository.Itc;
using Mc.Custom.Entity.ITC;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace CustomConsole.Task
{
    public class ITCClearBonusTime
    {
        private static ItcMallCardInfoRepo itcMallCardInfoRepo => RepositoryContainer.Resolve<ItcMallCardInfoRepo>();

        public static void Do()
        {
            System.Console.WriteLine("ITC清零积分时间刷新job");
            UpdateITCClearBonusTime().Wait();
        }

        private static long MallID => 11277;

        public static async System.Threading.Tasks.Task UpdateITCClearBonusTime()
        {
            var filePath = "File/ITCClearBonusTime";
            var sheetName = "Sheet1";
            var files = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory + (filePath));
            if (files != null)
            {
                System.Collections.Generic.Dictionary<string, DateTime> data = new Dictionary<string, DateTime>();
                foreach (var item in files)
                {
                    var fileName = Path.GetFileName(item).Replace(Path.GetExtension(item), "");
                    Console.WriteLine($"---------------{fileName}导入 开始------------");

                    var dataTable = ExcelHelper.ExcelToDataTable(sheetName, item, true);
                    var rowIndex = 0;
                    if (dataTable != null && dataTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            if (row != null)
                            {
                                string CardNo = row[0].ToString();
                                string Mobile = row[2].ToString();
                                string bonusTime = row[3].ToString();
                                string opType = row[5].ToString();
                                if(opType.Contains("-"))
                                {
                                    continue;
                                }
                                if (data.ContainsKey(Mobile))
                                {
                                    // 取第一次积分时间
                                    if (data[Mobile] > DateTime.Parse(bonusTime))
                                    {
                                        data[Mobile] = DateTime.Parse(bonusTime);
                                    }
                                }
                                else
                                {
                                    data.Add(Mobile, DateTime.Parse(bonusTime));
                                }

                                Console.WriteLine($"行数:{++rowIndex},CardNo:{CardNo},Mobile:{Mobile}");
                            }
                        }
                    }

                }
                // 设置所有数据为已清零，254为实际已清零数据（特殊处理）,然后更新清零时间及状态
                await itcMallCardInfoRepo.UpdateManyAsync(e => !e.IsClear, Builders<ItcMallCardInfo>.Update.Set(e=>e.IsClear,true)) ;
                foreach (var item in data)
                {
                    Console.WriteLine($"CardNo:{item.Key},BonusTime:{item.Value.ToString("yyyy-MM-dd HH:mm:ss")}");
                    var itcMallCard = await itcMallCardInfoRepo.GetAsync(s => s.MallID == MallID && s.Mobile == item.Key && s.IsClear == true && s.ID != 254);
                    if (itcMallCard == null)
                    {
                        Console.WriteLine("Mobile:{Mobile},未找到积分清零数据");
                    }
                    else
                    {
                        itcMallCard.ClearTime = item.Value.AddYears(1);
                        itcMallCard.IsClear = false;
                        await itcMallCardInfoRepo.UpdateOneAsync(s => s.ID == itcMallCard.ID, itcMallCard);
                    }
                }
            }
        }


    }
}
