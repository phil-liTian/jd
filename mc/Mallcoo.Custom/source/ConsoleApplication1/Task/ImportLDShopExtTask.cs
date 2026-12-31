using CustomConsole.Util;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.Entity.Mall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Task
{
    public class ImportLDShopExtTask
    {
        private static CrmShopExtRepo crmShopExtRepo => RepositoryContainer.Resolve<CrmShopExtRepo>();
        private static ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();

        public int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> dics = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                int temp = target - nums[i];
                if (dics.ContainsValue(temp))
                {
                    return new int[] { dics[temp],i};
                }
                dics.Add(temp,i);
            }
            throw new Exception("No two sum solution");
        }

        public static void ImportLDShopExt()
        {



            var filePath = "C:\\猫酷基础资料V4.xlsx";

            var mallIDs = new List<long>() { 11225, 11226, 11228, 11302, 11303, 11305, 11391, 11306, 11307, 11304, 10449 };
            var sheetName = "所有货号";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);
            Console.WriteLine("---------------商户货号 导入 开始--------------");
            var index = 1;
            foreach (DataRow row in dataTable.Rows)
            {
                // 货号
                var huohao = row[0].ToString();
                var ORGID = row[1].ToString();
                var storeCode = row[4].ToString();
                // storeCode 去掉前后$及空格
                storeCode = storeCode.Trim('$').Trim(' '); 
                Console.WriteLine($"当前货号{huohao},商户号{storeCode}------{index}");
                index++;

                var shopExt = crmShopExtRepo.GetAsync(e=>e.CrmShopCode == storeCode).GetAwaiter().GetResult();
                if (shopExt != null)
                {
                    if(shopExt.McShopID > 0 && shopExt.MallID == 0)
                    {
                        // 查询shopid
                        var shopID_Res = thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(storeCode, mallIDs).GetAwaiter().GetResult();
                        shopExt.MallID = shopID_Res.Item2;
                        crmShopExtRepo.FindOneAndUpdateAsync(e => e.ID == shopExt.ID, shopExt).GetAwaiter().GetResult();
                        continue;
                    }
                    else
                    {
                        shopExt.CreateTime = DateTime.Now;
                        shopExt.CrmShopCode = storeCode;
                        shopExt.ItemCode = huohao;
                        shopExt.ItemOrgID = ORGID;
                    }
                }
                else
                {
                    shopExt = new Mc.Custom.Entity.LD.CrmShopExt
                    {
                        CreateTime = DateTime.Now,
                        CrmShopCode = storeCode,
                        ItemCode = huohao,
                        ItemOrgID = ORGID,
                    };
                }
                // 查询shopid
                var shopIDRes = thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(storeCode, mallIDs).GetAwaiter().GetResult();
                shopExt.McShopID = shopIDRes.Item1;
                shopExt.MallID = shopIDRes.Item2;
                crmShopExtRepo.FindOneAndUpdateAsync(e => e.CrmShopCode == shopExt.CrmShopCode && e.McShopID == 0, shopExt, true).GetAwaiter().GetResult();
            }

            Console.WriteLine("---------------商户货号 导入 结束--------------");
        }

    }
}
