using CustomConsole.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.HuoLiCity
{
    public class CleanupBonus
    {
        private static long MallID => 11100;

        public static async System.Threading.Tasks.Task RunFangShanLvDi_11306()
        {
            Console.WriteLine("开始执行_上海活力城_清零积分计算!");
            DateTime time = new DateTime(2021, 01, 01, 00, 00, 00);
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "HuoLICityCleanupBonus\\清零积分.xlsx";
            var table = ExcelHelper.ExcelToDataTable("用户列表", basePath);
            var index = 1;
            var dt = new DataTable();
            // 标题
            dt.Columns.Add("MallID", typeof(string));
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("积分", typeof(double));
            dt.Columns.Add("清零结果", typeof(bool));
            dt.Columns.Add("异常信息", typeof(string));

            foreach (DataRow row in table.Rows)
            {
                DataRow dr = dt.NewRow();
                try
                {
                    dr["MallID"] = MallID;
                    dr["用户ID"] = row[1];
                    Console.WriteLine($"当前条数:{index++},UserID:{row[1]}");
                    var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = MallID,
                        IsCardDegree = false,
                        ISRealBonus = true,
                        UserID = row[1].ToString().ToLong()
                    });
                    if (mallCard.Code != 1 || mallCard.Data == null)
                    {
                        dr["异常信息"] = mallCard.Message;
                        dr["清零结果"] = false;
                        dt.Rows.Add(dr);
                        continue;
                    }
                    dr["积分"] = mallCard.Data.Bonus;
                    if (mallCard.Data.Bonus <= 0)
                    {
                        dr["清零结果"] = false;
                        dr["异常信息"] = "积分为0无需处理";
                        dt.Rows.Add(dr);
                        continue;
                    }

                    var BonusTime = DateTime.Now;
                    var modify_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = MallID,
                        UserID = mallCard.Data.UID,
                        //业务唯一单号
                        RefID = $"{MallID}{mallCard.Data.UID}{BonusTime.ToString("yyyyMMddHHmmssfff")}",
                        BonusTime = BonusTime,
                        BonusAction = Mc.ClientUser.Enum.BonusAction.Others,
                        Bonus = -mallCard.Data.Bonus,
                        Reason = "积分清零",
                    });
                    if (modify_res.Code != 1)
                    {
                        dr["清零结果"] = false;
                        dr["异常信息"] = modify_res.Message;
                        continue;
                    }
                    dt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    dr["异常信息"] = ex.Message;
                    dt.Rows.Add(dr);
                    continue;
                }
            }

            var memoryStream = dt.ExportExcel();
            var filename = string.Format("上海活力城_积分清零计算结果_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"), MallID);
            string path = AppDomain.CurrentDomain.BaseDirectory + "CleanupBonus";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            path = path + "\\" + filename;
            using (MemoryStream stream = new MemoryStream(memoryStream.ToArray()))
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    stream.WriteTo(fileStream);
                }
            }
            Console.WriteLine("执行完成_上海活力城_清零积分计算!");

        }
    }
}
