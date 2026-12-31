using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Util;
using Mc.Web.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console.ActivityConsole
{
    /// <summary>
    /// 活动数据查询导出
    /// </summary>
    public class ActivityExportService
    {
        private static PromotionRepo actRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        public static async Task DoUpdate()
        {
            //首先获取excel数据
            System.Console.WriteLine("获取券明细Excel数据...");
            var filePath = Path.Combine(AppContext.BaseDirectory, "支付数据.xlsx");
            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "Sheet1", true);
            if (dt == null)
            {
                System.Console.WriteLine("表格数据格式有误或者地址不正确，无法读取到相关的数据...");
                return;
            }
            var list = new List<ExportActivityModel>();
            ExportActivityModel model;
            bool isContinue = true;
            System.Console.WriteLine("共" + dt.Rows.Count + "条数据");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                try
                {
                    model = new ExportActivityModel();
                    var row = dt.Rows[i];

                    if (string.IsNullOrEmpty(row["MallID"].ToString()))
                    {
                        isContinue= false;
                        System.Console.WriteLine($"第{i+1}行的MallID没填写\n");
                        break;
                    }
                    model.MallID = Convert.ToInt64(row["MallID"]);

                    if (string.IsNullOrEmpty(row["ThirdPartyID"].ToString()))
                    {
                        isContinue = false;
                        System.Console.WriteLine($"第{i + 1}行的ThirdPartyID没填写\n");
                        break;
                    }
                    model.ThirdPartyID = Convert.ToInt64(row["ThirdPartyID"]);

                    list.Add(model);
                }
                catch (Exception ex)
                {
                    isContinue = false;
                    System.Console.WriteLine($"第{i + 1}行的数据有问题\n");
                    break;
                }
            }
            if(isContinue)
            {
                if (list.Count > 0)
                {
                    System.Console.WriteLine($"数据集合中共取到{list.Count}条数据");
                    var activityIdList = list.Select(o => o.ThirdPartyID).ToList().Distinct().ToList();
                    System.Console.WriteLine($"去重后,活动ID还剩{activityIdList.Count}条");
                    var activityList = await actRepo.GetListByIdList(idList: activityIdList);
                    if(activityList!=null && activityList.Count > 0)
                    {
                        var exportDt = ExchangeOrder(actList: activityList, exportList: list);
                        var basePaht = AppDomain.CurrentDomain.BaseDirectory;
                        var basePahtDirectoryInfo = new DirectoryInfo(basePaht);
                        if (!basePahtDirectoryInfo.Exists)
                        {
                            basePahtDirectoryInfo.Create();
                        }
                        var bathPath = basePaht + "/Export/";
                        var bathPathDirectoryInfo = new DirectoryInfo(bathPath);
                        if (!bathPathDirectoryInfo.Exists)
                        {
                            basePahtDirectoryInfo.Create();
                        }
                        try
                        {
                            string fileName = "导出数据记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                            ExcelHelper.ExportExcel(exportDt, bathPath, fileName);
                        }
                        catch
                        {
                            System.Console.WriteLine("导出数据失败");
                        }

                    }
                    else
                    {
                        System.Console.WriteLine("查询活动没有数据");
                    }

                }
                else
                {
                    System.Console.WriteLine("数据集合中未有正常数据");
                }
            }
            else
            {
                System.Console.WriteLine("请先处理Excel问题");
            }


            System.Console.WriteLine("流程结束...");
        }

        private static DataTable ExchangeOrder(List<Promotion> actList, List<ExportActivityModel> exportList)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("活动ID", typeof(string));
            table.Columns.Add("是否免费", typeof(string));
            table.Columns.Add("支付积分", typeof(string));
            table.Columns.Add("支付价格", typeof(string));
            foreach(var item in exportList)
            {
                DataRow row = table.NewRow();
                row["商场ID"] = item.MallID;
                row["活动ID"] = item.ThirdPartyID;
                var model = actList.Find(x => x.ID == item.ThirdPartyID);
                if (model != null)
                {
                    row["是否免费"] = model.PayType == Enum.PromotionPayType.Free?"是":"否";
                    row["支付积分"] = (model.PayType == Enum.PromotionPayType.Mixed || model.PayType == Enum.PromotionPayType.AllBonus) ? model.DeductionBonus : 0;
                    row["支付价格"] = (model.PayType == Enum.PromotionPayType.Mixed || model.PayType == Enum.PromotionPayType.AllMoney) ? model.PayAmount : 0;
                }
                else
                {
                    row["是否免费"] = "找不到数据";
                    row["支付积分"] = "找不到数据";
                    row["支付价格"] = "找不到数据";
                }

                table.Rows.Add(row);
            }
            return table;
        }
    }
}
