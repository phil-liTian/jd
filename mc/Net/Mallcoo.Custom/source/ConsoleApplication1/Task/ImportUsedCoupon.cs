using CustomConsole.Util;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.Entity.Mall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class ImportUsedCoupon
    {

        public static async System.Threading.Tasks.Task ImportUsedCouponList(long mallid,long cVRID)
        {

            var filePath = @"D:\penghaiqing3\Desktop\7bcfva0f-68f1-4a23-864a-2ab0315f4970.xls";

            //var data = ExcelHelper.ReadExcel(filePath, 1, new NpoiDataType[] { });

            Console.WriteLine("---------------券 导入 开始------------");

            var sheetName = "Sheet1";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);

            foreach (DataRow row in dataTable.Rows)
            {
                // MallID,Name,SendTime,UserID,VCode,

                await Mc.Custom.Client.APIClient.GetInstance.MQCouponUseNotify(new Mc.Custom.ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyRequest
                {
                    MallType = "WYGroupCouponUse",
                    Data = new Mc.Custom.ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyModel
                    {
                        MallID = mallid,
                        CVRID = cVRID,
                        Name = row[6].ToString(),
                        SendTime = DateTime.Parse(row[22].ToString()),
                        UserID = long.Parse(row[15].ToString()),
                        VCode = row[9].ToString(),
                    }
                });
                Console.WriteLine("导入成功"+ row[9].ToString());
            }



            Console.WriteLine("---------------国家代码 导入 结束--------------");

        }

        public static async System.Threading.Tasks.Task EndActivity()
        {

            var filePath = @"D:\penghaiqing3\Desktop\已结算营销活动清单.xlsx";

            Console.WriteLine("---------------已结算活动终止开始------------");

            var sheetName = "Sheet1";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);

            foreach (DataRow row in dataTable.Rows)
            {
                await Mc.Custom.Client.APIClient.GetInstance.MarketingProductEventEndNotice(new Mc.Custom.ClientApp.Service.ContractModel.XCWY.MarketingProductEventEndNoticeRequest
                {
                    MainPrjID = row[1].ToString(),
                    ProductIDs = new List<string> { row[0].ToString() }
                });
                Console.WriteLine("终止成功" + row[0].ToString());
            }

            Console.WriteLine("---------------已结算活动终止结束--------------");

        }
    }
}
