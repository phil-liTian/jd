using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Gift
{
    public class GiftDealWorker
    {
        public static async System.Threading.Tasks.Task CombinGiftName(int sheetIndex = 3)
        {
            string filePath = "D:\\penghaiqing3\\Desktop\\积分换礼券投放2.xlsx";
            IWorkbook workbook;
            using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                workbook = new XSSFWorkbook(file);
            }

            // 工作表索引，从0开始
            ISheet sheet = workbook.GetSheetAt(sheetIndex);
            int startRow = 1; // 起始行索引，通常第一行是标题栏，所以从第二行开始读取数据
            int endRow = sheet.LastRowNum;

            for (int rowIndex = startRow; rowIndex <= endRow; rowIndex++)
            {
                IRow row = sheet.GetRow(rowIndex);

                try
                {
                    if (row != null)
                    {
                        await Console.Out.WriteLineAsync("当前操作--"+ rowIndex + "--行");
                        // 在当前行的最后一列后新增两列
                        int lastCellIndex = row.LastCellNum;
                        ICell newCell1 = row.CreateCell(lastCellIndex);
                        ICell newCell2 = row.CreateCell(lastCellIndex + 1);
                        ICell newCell3 = row.CreateCell(lastCellIndex + 2);

                        ICell mid_cell = row.GetCell(4);// 商场ID
                        ICell giftid_cell = row.GetCell(10);// 礼品ID

                        if (mid_cell != null)
                        {
                            // 获取原始单元格的值
                            string midValue = mid_cell.ToString();
                            string gidValue = giftid_cell.ToString();
                            // 调用礼品API
                            // 导入
                            HttpWebRequest httpWebRequest = WebRequest.Create("https://m.mallcoo.cn/api/gift/giftmanager/GetGiftInfoDetail\r\n") as HttpWebRequest;
                            httpWebRequest.Method = "POST";
                            httpWebRequest.ContentType = "application/json";
                            // request
                            byte[] data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new
                            {
                                mid = midValue,
                                gid = gidValue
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
                                var giftResult = JsonConvert.DeserializeObject<GiftRes>(responseText);
                                // 修改单元格的值
                                if (giftResult.m == 1)
                                {
                                    await Console.Out.WriteLineAsync("当前礼品--" + giftResult.d.n);
                                    newCell1.SetCellValue(giftResult.d.n);
                                    newCell2.SetCellValue(giftResult.d.ExchangeStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                    newCell3.SetCellValue(giftResult.d.ExchangeEndTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    continue;
                }
            }

            string outputFilePath = "D:\\penghaiqing3\\Desktop\\积分换礼券投放生成.xlsx";
            using (FileStream file = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(file);
            }
        }
    }

    public class GiftRes
    {
        public int m { get; set; }
        public GiftSModel d { get; set; }
    }

    public class GiftSModel {
        /// <summary>
        /// 礼品名称
        /// </summary>
        public string  n { get; set; }

        /// <summary>
        /// 兑换开始
        /// </summary>
        public DateTime ExchangeStartTime { get; set; }

        /// <summary>
        /// 兑换结束时间
        /// </summary>
        public DateTime ExchangeEndTime { get; set; }
    }

}
