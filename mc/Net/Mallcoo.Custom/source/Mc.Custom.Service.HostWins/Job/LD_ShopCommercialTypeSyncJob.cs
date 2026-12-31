using Mc.Custom.Entity.LD;
using Mc.Custom.MP.Repository;
using Mc.Custom.Service.HostWins.Model;
using Mc.Custom.Service.HostWins.Util;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.Service.HostWins.Job
{
    /// <summary>
    /// 商户业态同步服务
    /// </summary>
    public class LD_ShopCommercialTypeSyncJob :  IJob
    {
        private SyncRecordRepository syncRecordRepository => RepositoryContainer.Resolve<SyncRecordRepository>();
        private CrmShopSyncLogRepository crmShopSyncLogRepository => RepositoryContainer.Resolve<CrmShopSyncLogRepository>();
        private CrmShopExtRepository crmShopExtRepository => RepositoryContainer.Resolve<CrmShopExtRepository>();
        private CommercialTypeShipRepository commercialTypeShipRepository => RepositoryContainer.Resolve<CommercialTypeShipRepository>();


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

        public async Task Invoke() {
            Mc.Util.LocalLog.GetInstance.LogInfo($"商户业态信息同步-{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");

            // 获取配置的商场
            var config_online_mallids = new List<long>() { 11224 };
            var config_private_mallids = new List<long>() { 11224 };
            var config_offline_mallids = new List<string>() { "000010" };
            // 此处的配置是 线上crm#私有crm#线下crm,线上crm#私有crm#线下crm,线上crm#私有crm#线下crm
            // 10781#16#000010,10226#36#000010,10225#37#001669
            var config_mallid_res =  await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigByKeyAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest {
                ConfigKey = "ShopSyncMallIDS"
            });
            if(config_mallid_res.Code !=0)
            {
                config_mallid_res.Data.ConfigValue.Split(',').ToList().ForEach(e=> {
                    var mallids = e.Split('#');
                    config_online_mallids.Add(Convert.ToInt64(mallids[0]));
                    config_private_mallids.Add(Convert.ToInt64(mallids[1]));
                    config_offline_mallids.Add(mallids[2]);
                }) ;
            }

            foreach (var mallid in config_online_mallids)
            {
                var it_index = config_online_mallids.IndexOf(mallid);

                var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.CommercialType && e.MallID == mallid);
                // 默认拉取一个月的数据
                var startTime = DateTime.Now.AddMonths(-6);
                var endTime = DateTime.Now;
                if (lastRecord != null)
                {
                    // 下次运行
                    startTime = lastRecord.LastSyncTime;
                }
                if (endTime.Subtract(startTime).TotalDays>32)
                {
                    endTime = startTime.AddMonths(1);
                }
                try
                {
                    #region 商户业态信息同步
                    var shoplist_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = mallid,
                        Method = "GetOperationInfo",
                        Args = new List<string> { startTime.ToString("yyyy-MM-dd HH:mm:ss"), endTime.ToString("yyyy-MM-dd HH:mm:ss") }
                    });
                    if (shoplist_res.Code != 1)
                    {
                        continue;
                    }

                    var commList = shoplist_res.Data.GetJsonString("operationTypeList").ToJsonObject<List<CommercialTypeModel>>();
                    foreach (var commercial in commList)
                    {
                        try
                        {
                            var update_comm_f = new
                            {
                                MallID = config_private_mallids[it_index],
                                Level = 1,
                                Name = commercial.operationTypeDesc1,
                                ThirdMallCategoryID = commercial.operationType1,
                                Status = 1,
                            };
                            var updateshop_f_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = mallid,
                                Method = "MallCategoryAddModify",
                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_comm_f) }
                            });
                            if(updateshop_f_res.Code != 1)
                            {
                                Mc.Util.LocalLog.GetInstance.LogInfo($"商户一级业态“{commercial.operationTypeDesc1}”同步失败");
                            }

                            var update_comm_s = new
                            {
                                MallID = config_private_mallids[it_index],
                                Level = 2,
                                Name = commercial.operationTypeDesc2,
                                ThirdMallCategoryID = commercial.operationType2,
                                ParentThirdMallCategoryID = commercial.operationType1,
                                Status = 1,
                            };
                            var updateshop_s_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = mallid,
                                Method = "MallCategoryAddModify",
                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_comm_s) }
                            });
                            if (updateshop_s_res.Code != 1)
                            {
                                Mc.Util.LocalLog.GetInstance.LogInfo($"商户二级业态“{commercial.operationTypeDesc1}-{commercial.operationTypeDesc2}”同步失败");
                            }
                        }
                        catch (Exception ex)
                        {
                            Mc.Util.LocalLog.GetInstance.LogError("商户业态同步异常" + ex.Message, ex);
                        }
                    }

                    if (lastRecord == null)
                    {
                        lastRecord = new SyncRecord
                        {
                            Module = Enum.LD.SyncModule.CommercialType,
                            LastSyncTime = endTime,
                            MallID  = mallid
                        };
                    }
                    else
                    {
                        lastRecord.LastSyncTime = endTime;
                    }
                    await syncRecordRepository.FindOneAndUpdateAsync(e =>e.MallID == mallid && e.Module == Enum.LD.SyncModule.CommercialType, lastRecord, true);
                    #endregion
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError("商户业态同步异常" + ex.Message, ex);
                }
            }
        }
    }
}

