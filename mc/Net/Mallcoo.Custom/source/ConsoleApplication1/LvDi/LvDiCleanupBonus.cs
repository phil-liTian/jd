using CustomConsole.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.LvDi
{
    public class LvDiCleanupBonus
    {
        private static long FangShanMallID => 11306;

        public static async void RunFangShanLvDi_11306()
        {
            Console.WriteLine("开始执行_房山绿地缤纷城_清零积分计算!");
            DateTime time = new DateTime(2021, 01, 01, 00, 00, 00);
            List<MallCardCleanupBonusEntity> mallCardCleanups = new List<MallCardCleanupBonusEntity>();
            //var table = "房山绿地缤纷城.xlsx".ReadExcelToDataTable("Sheet1");
            DataTable table = new DataTable();
            var index = 1;

            List<string> mobiles = new List<string>()
            {
                "13301234646", "18501310310",// 当前积分为0
                "18515406636", "15701630931",// 当前积分=待清零积分
                "18501251199", "13910465476",// 21年无新增积分
                "13120099007", "15901401835",// 用户当前积分值变更为此数值
                "13810883415", "13020072868" // 21年新增积分为负值
            };

            foreach (DataRow row in table.Rows)
            {
                if (mobiles.Contains(row[3].ToString()))
                {
                    continue;
                }
                Console.WriteLine($"当前条数:{index++},UserID:{row[0]}");

                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = FangShanMallID,
                    IsCardDegree = false,
                    ISRealBonus = true,
                    Mobile = row[3].ToString()
                });
                if (mallCard.Code != 1)
                {
                    continue;
                }
                if (mallCard.Data == null)
                {
                    continue;
                }

                MallCardCleanupBonusEntity mallCardCleanup = new MallCardCleanupBonusEntity()
                {
                    Bonus = mallCard.Data.Bonus,
                    MallID = mallCard.Data.MallID,
                    UserID = mallCard.Data.UID,
                    Mobile = row[3].ToString()
                };

                if (mallCard.Data.Bonus > 0)
                {
                    List<Mc.ClientUser.Service.ContractModel.BonusHistoryCModel> list = new List<Mc.ClientUser.Service.ContractModel.BonusHistoryCModel>();

                    var pageIndex = 1;
                    var pageSize = 20;
                    var isGetAgain = true;

                    do
                    {
                        var bonusHistory = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new Mc.ClientUser.Service.ContractModel.BonusHistoryCModelRequest()
                        {
                            MallID = FangShanMallID,
                            UserID = mallCard.Data.UID,
                            PageIndex = pageIndex++,
                            PageSize = pageSize
                        });
                        if (bonusHistory.Code != 1)
                        {
                            break;
                        }
                        if (bonusHistory.Data == null || bonusHistory.Data.BonusHistoryList == null)
                        {
                            break;
                        }
                        list.AddRange(bonusHistory.Data.BonusHistoryList);
                        if (bonusHistory.Data.BonusHistoryList.Count < pageSize)
                        {
                            isGetAgain = false;
                        }
                    } while (isGetAgain);

                    if (list.Any())
                    {
                        list = list.Where(s => s.BonusTime.HasValue && s.BonusTime.Value >= time).ToList();
                        var addBonus = list.Where(s => s.Bonus > 0).Sum(s => s.Bonus);
                        var jianBonus = list.Where(s => s.Bonus < 0).Sum(s => Math.Abs(s.Bonus));
                        mallCardCleanup.IncreaseBonus = addBonus;
                        mallCardCleanup.ReduceBonus = jianBonus;
                        mallCardCleanup.CleanupBonus = addBonus - jianBonus;
                        mallCardCleanup.BonusList = list.Count;
                    }
                }

                mallCardCleanups.Add(mallCardCleanup);

            }
            Console.WriteLine("房山绿地缤纷城_清零积分计算执行完成!");

            var memoryStream = GetCleanupBonusDataTable(mallCardCleanups).ExportExcel();
            var filename = string.Format("房山绿地缤纷城_积分清零计算结果_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"), FangShanMallID);
            string path = AppDomain.CurrentDomain.BaseDirectory + "//CleanupBonus";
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

            foreach (var item in mallCardCleanups)
            {
                // 若待清零积分=0 当前积分=0
                if (item.Bonus == 0)
                {
                    continue;
                }
                // 待清零积分=当前积分
                if (item.CleanupBonus == item.Bonus)
                {
                    continue;
                }
                var BonusTime = DateTime.Now.AddHours(1).AddMinutes(10);
                var modify_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = item.MallID,
                    UserID = item.UserID,
                    //业务唯一单号
                    RefID = $"{item.MallID}{item.UserID}{BonusTime.ToString("yyyyMMddHHmmssfff")}",
                    BonusTime = BonusTime,
                    BonusAction = Mc.ClientUser.Enum.BonusAction.BonusClear_Redu,
                    Bonus = item.CleanupBonus <= 0 ? -item.Bonus : -(item.Bonus - item.CleanupBonus),
                    Reason = "积分清零"
                });
                Console.WriteLine($"MallID:{item.MallID},UserID:{item.UserID},Code:{modify_res.Code},Message:{modify_res.Message}");
            }

        }

        private static long DaXingMallID => 11391;

        public static async void RunDaXingLvDi_11391()
        {
            Console.WriteLine("开始执行_大兴绿地缤纷城_清零积分计算!");
            DateTime time = new DateTime(2021, 01, 01, 00, 00, 00);
            List<MallCardCleanupBonusEntity> mallCardCleanups = new List<MallCardCleanupBonusEntity>();
            var table = new DataTable();// "大兴绿地缤纷城.xlsx".ReadExcelToDataTable("Sheet1");
            var index = 1;
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine($"当前条数:{index++},UserID:{row[0]}");

                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = DaXingMallID,
                    IsCardDegree = false,
                    ISRealBonus = true,
                    Mobile = row[3].ToString()
                });
                if (mallCard.Code != 1)
                {
                    continue;
                }
                if (mallCard.Data == null)
                {
                    continue;
                }

                MallCardCleanupBonusEntity mallCardCleanup = new MallCardCleanupBonusEntity()
                {
                    Bonus = mallCard.Data.Bonus,
                    MallID = mallCard.Data.MallID,
                    UserID = mallCard.Data.UID,
                    Mobile = row[3].ToString()
                };

                if (mallCard.Data.Bonus > 0)
                {
                    List<Mc.ClientUser.Service.ContractModel.BonusHistoryCModel> list = new List<Mc.ClientUser.Service.ContractModel.BonusHistoryCModel>();

                    var pageIndex = 1;
                    var pageSize = 20;
                    var isGetAgain = true;

                    do
                    {
                        var bonusHistory = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new Mc.ClientUser.Service.ContractModel.BonusHistoryCModelRequest()
                        {
                            MallID = DaXingMallID,
                            UserID = mallCard.Data.UID,
                            PageIndex = pageIndex++,
                            PageSize = pageSize
                        });
                        if (bonusHistory.Code != 1)
                        {
                            break;
                        }
                        if (bonusHistory.Data == null || bonusHistory.Data.BonusHistoryList == null)
                        {
                            break;
                        }
                        list.AddRange(bonusHistory.Data.BonusHistoryList);
                        if (bonusHistory.Data.BonusHistoryList.Count < pageSize)
                        {
                            isGetAgain = false;
                        }
                    } while (isGetAgain);

                    if (list.Any())
                    {
                        list = list.Where(s => s.BonusTime.HasValue && s.BonusTime.Value >= time).ToList();
                        var addBonus = list.Where(s => s.Bonus > 0).Sum(s => s.Bonus);
                        var jianBonus = list.Where(s => s.Bonus < 0).Sum(s => Math.Abs(s.Bonus));
                        mallCardCleanup.IncreaseBonus = addBonus;
                        mallCardCleanup.ReduceBonus = jianBonus;
                        mallCardCleanup.CleanupBonus = addBonus - jianBonus;
                        mallCardCleanup.BonusList = list.Count;
                    }
                }

                mallCardCleanups.Add(mallCardCleanup);

            }
            Console.WriteLine("大兴绿地缤纷城_清零积分计算执行完成!");

            var memoryStream = GetCleanupBonusDataTable(mallCardCleanups).ExportExcel();
            var filename = string.Format("大兴绿地缤纷城_积分清零计算结果_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"), DaXingMallID);
            string path = AppDomain.CurrentDomain.BaseDirectory + "//CleanupBonus";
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

            foreach (var item in mallCardCleanups)
            {
                // 若待清零积分=0 当前积分=0
                if (item.Bonus == 0)
                {
                    continue;
                }
                // 待清零积分=当前积分
                if (item.CleanupBonus == item.Bonus)
                {
                    continue;
                }
                var BonusTime = DateTime.Now.AddHours(1).AddMinutes(10);
                var modify_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = item.MallID,
                    UserID = item.UserID,
                    //业务唯一单号
                    RefID = $"{item.MallID}{item.UserID}{BonusTime.ToString("yyyyMMddHHmmssfff")}",
                    BonusTime = BonusTime,
                    BonusAction = Mc.ClientUser.Enum.BonusAction.BonusClear_Redu,
                    Bonus = item.CleanupBonus <= 0 ? -item.Bonus : -(item.Bonus - item.CleanupBonus),
                    Reason = "积分清零"
                });
                Console.WriteLine($"MallID:{item.MallID},UserID:{item.UserID},Code:{modify_res.Code},Message:{modify_res.Message}");
            }

        }

        public static DataTable GetCleanupBonusDataTable(List<MallCardCleanupBonusEntity> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商场MallID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("会员Mobile", typeof(string));
            dt.Columns.Add("当前积分", typeof(string));
            dt.Columns.Add("待清零积分", typeof(string));
            dt.Columns.Add("增加积分", typeof(string));
            dt.Columns.Add("减少积分", typeof(string));
            dt.Columns.Add("积分总条数", typeof(string));
            if (list != null)
            {
                foreach (var order in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["商场MallID"] = order.MallID;
                    dr["UserID"] = order.UserID;
                    dr["会员Mobile"] = order.Mobile;
                    dr["当前积分"] = order.Bonus;
                    dr["待清零积分"] = order.CleanupBonus;
                    dr["增加积分"] = order.IncreaseBonus;
                    dr["减少积分"] = order.ReduceBonus;
                    dr["积分总条数"] = order.BonusList;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
    }

    public class MallCardCleanupBonusEntity
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string Mobile { get; set; }
        public long BonusList { get; set; }
        /// <summary>
        /// 当前积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 待清理积分
        /// </summary>
        public double CleanupBonus { get; set; }
        /// <summary>
        /// 增加积分
        /// </summary>
        public double IncreaseBonus { get; set; }
        /// <summary>
        /// 减少积分
        /// </summary>
        public double ReduceBonus { get; set; }

    }
}
