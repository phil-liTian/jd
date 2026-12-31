using Mc.Custom.Entity.LD;
using Mc.Custom.MP.Repository;
using Mc.Custom.Service.HostWins.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    /// <summary>
    /// 商户货物编号同步服务
    /// </summary>
    public class LD_ShopExtSyncJob : IJob
    {
        private SyncRecordRepository syncRecordRepository => RepositoryContainer.Resolve<SyncRecordRepository>();
        private CrmShopExtRepository crmShopExtRepository => RepositoryContainer.Resolve<CrmShopExtRepository>();


        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    // 业务处理
                    await Invoke();
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        public async Task Invoke()
        {
            Mc.Util.LocalLog.GetInstance.LogInfo($"商户货号信息同步-{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");

            // 获取配置的商场
            var config_mallids = new List<long>() {  };
            var sync_saledata_mallids = new List<int>() {  };
            // 此处的配置是 线上crm#私有crm#线下crm#是否同步商铺数据,线上crm#私有crm#线下crm#是否同步商铺数据,线上crm#私有crm#线下crm#是否同步商铺数据（不等于1为商户同步周期）
            var config_mallid_res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigByKeyAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                ConfigKey = "ShopSyncMallIDS"
            });
            if (config_mallid_res.Code != 0)
            {
                config_mallid_res.Data.ConfigValue.Split(',').ToList().ForEach(e =>
                {
                    var mallids = e.Split('#');
                    config_mallids.Add(Convert.ToInt64(mallids[0]));
                    if (mallids.Length == 3)
                        sync_saledata_mallids.Add(1);
                    else
                        sync_saledata_mallids.Add(Convert.ToInt32(mallids[3]));
                });
            }

            foreach(var mallid  in config_mallids)
            {
                var it_index = config_mallids.IndexOf(mallid);
                if (sync_saledata_mallids[it_index] != 1)
                {
                    continue;
                }

                var lastRecord = await syncRecordRepository.GetAsync(e => e.MallID == mallid && e.Module == Enum.LD.SyncModule.ItemNo);
                // 默认拉取一个月的数据
                var startTime = DateTime.Now.AddMonths(-7);
                var endTime = DateTime.Now;
                if (lastRecord != null)
                {
                    startTime = lastRecord.LastSyncTime;
                }
                else
                {
                    // 首次执行,自定义执行的时间
                    var month_mallid_res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                    {
                        MallID = mallid,
                        ConfigKey = "Sync_Shop_First_Time_Month"
                    });
                    if (month_mallid_res.Code == 1 || month_mallid_res.Data != null)
                    {

                        startTime = DateTime.Now.AddMonths(-Convert.ToInt32(month_mallid_res.Data.ConfigValue));
                    }
                }
                if (endTime.Subtract(startTime).TotalDays > 2)
                {
                    endTime = startTime.AddDays(1);
                }
                #region 货号信息
                try
                {
                    var shopExtList = new List<ShopExtModel>();
                    var itemcodelist_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 11225,
                        Method = "GetItemMasterInfo",
                        Args = new List<string> { startTime.ToString("yyyy-MM-dd HH:mm:ss"), endTime.ToString("yyyy-MM-dd HH:mm:ss") }
                    });
                    if (itemcodelist_res.Code == -1 && itemcodelist_res.Message.Contains("接口超时"))
                    {
                        var itemcodelist_res_inner = HttpUtil.GetShopExt(new List<string> { startTime.ToString("yyyy-MM-dd HH:mm:ss"), endTime.ToString("yyyy-MM-dd HH:mm:ss") });
                        shopExtList = itemcodelist_res_inner.GetJsonString("itemMasterList").ToJsonObject<List<ShopExtModel>>();
                    }
                    else if (itemcodelist_res.Code == 1)
                    {
                        shopExtList = itemcodelist_res.Data.GetJsonString("itemMasterList").ToJsonObject<List<ShopExtModel>>();
                    }
                    else
                    {
                        continue;
                    }

                    //var itemcodelist_res_inner = HttpUtil.GetShopExt(new List<string> { startTime.ToString("yyyy-MM-dd HH:mm:ss"), endTime.ToString("yyyy-MM-dd HH:mm:ss") });
                    //shopExtList = itemcodelist_res_inner.GetJsonString("itemMasterList").ToJsonObject<List<ShopExtModel>>();

                    if (shopExtList != null && shopExtList.Count > 0)
                    {
                        foreach (var shopExt in shopExtList)
                        {
                            //Mc.Util.LocalLog.GetInstance.LogInfo("商户货号同步--" + JsonConvert.SerializeObject(shopExt));
                            if (string.IsNullOrEmpty(shopExt.storeCode))
                            {
                                continue;
                            }
                            var ext = new CrmShopExt
                            {
                                CreateTime = DateTime.Now,
                                CrmShopCode = shopExt.storeCode,
                                ItemCode = shopExt.itemCode,
                                ItemOrgID = shopExt.itemOrgId,
                                MallID = mallid
                            };
                            await crmShopExtRepository.FindOneAndUpdateAsync(e => e.CrmShopCode == ext.CrmShopCode && e.McShopID == 0, ext, true);
                        }
                    }
                    if (lastRecord == null)
                    {
                        lastRecord = new SyncRecord
                        {
                            Module = Enum.LD.SyncModule.ItemNo,
                            LastSyncTime = endTime,
                            MallID = mallid
                        };
                    }
                    else
                    {
                        lastRecord.LastSyncTime = endTime;
                    }
                    await syncRecordRepository.FindOneAndUpdateAsync(e =>e.MallID == mallid && e.Module == Enum.LD.SyncModule.ItemNo, lastRecord, true);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError("商户货号同步异常" + ex.Message, ex);
                }
                #endregion
            }
        }
    }
}
