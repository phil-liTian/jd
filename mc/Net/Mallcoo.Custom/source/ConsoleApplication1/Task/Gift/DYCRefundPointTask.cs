using Mc.ClientUser.Service.ContractModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Task.Gift
{
    public  class DYCRefundPointTask
    {
        public static async System.Threading.Tasks.Task RefundPoint(long mallId) 
        {
            // 假设Excel文件位于项目根目录下的"Files"文件夹中
            string relativePath = "File/有券多扣积分.xlsx";
            string logFilePath = $"File/log.txt"; // 日志文件的路径
            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                // 获取项目的当前工作目录
                string currentDirectory = Directory.GetCurrentDirectory();

                // 构建完整的文件路径
                string filePath = Path.Combine(currentDirectory, relativePath);

                // 检查文件是否存在
                if (File.Exists(filePath))
                {
                    using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        IWorkbook workbook = new XSSFWorkbook(fs);
                        ISheet sheet = workbook.GetSheetAt(0); // 获取第一个工作表
                                                               // 遍历工作表中的行和列
                        for (int rowNum = 1; rowNum <= sheet.LastRowNum; rowNum++)
                        {
                            Console.Write(rowNum + "\t");
                            writer.Write(rowNum + "\t");
                            try
                            {
                                IRow row = sheet.GetRow(rowNum);
                                if (row != null)
                                {
                                    ICell cell = row.GetCell(0); // 假设我们要计算第一列的和
                                    if (cell!=null) {
                                        var mobile = cell.ToString().Trim(); 
                                        Console.Write(mobile + "\t");
                                        writer.Write(mobile + "\t");
                                        #region 用户中心扣减积分
                                        var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                                        {
                                            MallID = mallId,
                                            Mobile = mobile
                                        });
                                        if (userRes.Code == 1)
                                        {
                                            Console.Write(userRes.Data.ID + "\t");
                                            writer.Write(userRes.Data.ID + "\t");

                                            var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                                            {
                                                Bonus = 9,
                                                BonusAction = Mc.ClientUser.Enum.BonusAction.GiftReturn,
                                                BonusTime = DateTime.Now,
                                                CreatorID = userRes.Data.ID,
                                                Creator = userRes.Data.UserName,
                                                MallID = mallId,
                                                Reason = "积分换礼失败退还积分",
                                                UserID = userRes.Data.ID,
                                                Cost = 0,
                                                RefID = "gift-" + mobile + "-pr",
                                            });
                                            if (bonusResult.Code == 1)
                                            {
                                                Console.Write( "成功\t");
                                                writer.Write("成功\t");
                                            }
                                            else
                                            {
                                                Console.Write("调整积分失败：" + bonusResult.Message + "\t");
                                                writer.Write("调整积分失败:" + bonusResult.Message + "\t");
                                            }
                                        }
                                        else
                                        {

                                            Console.Write("未获取到用户信息：" + userRes.Message + "\t");
                                            writer.Write("未获取到用户信息:" + userRes.Message + "\t");
                                        }
                                        #endregion
                                    }

                                }
                            }
                            catch (Exception ex)
                            {
                                Console.Write("失败：" + ex.Message + "\t");
                                writer.Write("失败：" + ex.Message + "\t");
                            }
                            finally
                            {
                                Console.WriteLine("");
                                writer.WriteLine("");
                            }

                        }
                        // 关闭工作簿
                        workbook.Close();
                    }
                }
                else
                {
                    Console.WriteLine("文件不存在！");
                }
            }
        }
    }
}
