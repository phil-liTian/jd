using Mc.Custom.Entity.LD;
using Mc.Custom.MP.Repository;
using Mc.Custom.Service.HostWins.Util;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    public class LD_SalesDataSyncJob : IJob
    {
        private SyncRecordRepository syncRecordRepository => RepositoryContainer.Resolve<SyncRecordRepository>();
        private CrmShopExtRepository crmShopExtRepository => RepositoryContainer.Resolve<CrmShopExtRepository>();
        private CrmShopSyncLogRepository crmShopSyncLogRepository => RepositoryContainer.Resolve<CrmShopSyncLogRepository>();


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
            Mc.Util.LocalLog.GetInstance.LogInfo($"销售数据同步-{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");

            // 获取配置的商场
            var config_online_mallids = new List<long>() {  };
            var config_private_mallids = new List<long>() {  };
            var config_offline_mallids = new List<string>() {  };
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
                    config_online_mallids.Add(Convert.ToInt64(mallids[0]));
                    config_private_mallids.Add(Convert.ToInt64(mallids[1]));
                    config_offline_mallids.Add(mallids[2]);
                    if (mallids.Length == 3)
                        sync_saledata_mallids.Add(1);
                    else
                        sync_saledata_mallids.Add(Convert.ToInt32(mallids[3]));
                });
            }

            foreach (var mallid in config_online_mallids)
            {
                var it_index = config_online_mallids.IndexOf(mallid);
                if (sync_saledata_mallids[it_index] != 1)
                {
                    continue;
                }
                var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.SaleData && e.MallID == mallid);
                // 默认拉取一个月的数据
                var startTime = DateTime.Now.AddMonths(-6);
                var endTime = DateTime.Now;
                if (lastRecord != null)
                {
                    // 下次运行
                    startTime = lastRecord.LastSyncTime;
                }
                if (endTime.Subtract(startTime).TotalDays > 32)
                {
                    endTime = startTime.AddMonths(1);
                }
                try
                {
                    // 1.查询销售数据
                    var salelist_res = await Mc.Content.Service.Client.APIClient.GetInstance.GetSalesDataByTime(new Content.Service.ContractModel.Sales.Params.GetSalesDataRequest
                    {
                        MallID = mallid,
                        StartTime = startTime,
                        EndTime = endTime
                    });
                    if (salelist_res.Code != 0 && salelist_res.Data != null)
                    {
                        foreach (var sale in salelist_res.Data)
                        {
                            var saleModel = new SaleDataModel
                            {
                                ID = sale.ID,
                                IncomeAmount = sale.IncomeAmount,
                                IncomeCount = sale.IncomeCount,
                                IncomeDate = sale.IncomeDate,
                                MallID = sale.MallID,
                                MallName = sale.MallName,
                                Reason = sale.Reason,
                                ShopID = sale.ShopID,
                                ShopName = sale.ShopName,
                                Status = (int)sale.Status
                            };
                            if(saleModel.Status == 0)
                            {
                                // 冻结不处理
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    MallID = mallid,
                                    SyncResult = false,
                                    SyncStatus = Enum.LD.SyncStatus.Fail,
                                    ErrLog = $"消费信息已冻结不同步",
                                    SyncTime = DateTime.Now,
                                    McShopID = sale.ShopID,
                                    Name = sale.ShopName,
                                    SaleData = saleModel,
                                    SyncDest = Enum.LD.SyncDest.OfflineCRM,
                                    SyncType = Enum.LD.SyncType.SalesData
                                });
                                continue;
                            }
                            // 根据shopid 查询货号等信息
                            var shopExt = await crmShopExtRepository.GetAsync(CrmShopExtRepository.Filter.Where(e => e.McShopID == saleModel.ShopID),
                                sort: CrmShopExtRepository.Sort.Descending(e=>e.ID));
                            if (shopExt == null)
                            {
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    MallID = mallid,
                                    SyncResult = false,
                                    SyncStatus = Enum.LD.SyncStatus.Fail,
                                    ErrLog = $"未匹配到该商户的货号信息",
                                    SyncTime = DateTime.Now,
                                    McShopID = sale.ShopID,
                                    Name = sale.ShopName,
                                    SaleData = saleModel,
                                    SyncDest = Enum.LD.SyncDest.OfflineCRM,
                                    SyncType = Enum.LD.SyncType.SalesData
                                });
                                continue;
                            }
                            var docKey = $"{saleModel.MallID}{saleModel.ID.ToString().PadLeft(5, '0')}";
                            var docNo = $"{saleModel.MallID}{saleModel.IncomeDate.ToString("yyyyMMdd")}{saleModel.ID.ToString().PadLeft(4, '0')}";
                            docKey = docNo;
                            var srcDocNo = "";
                            if (saleModel.Status!=1)
                            {
                                srcDocNo = docNo;
                                docNo += "def";
                                docKey += "def";
                            }
                            var sale_param = new
                            {
                                apiKey  = HttpUtil.ApiKey,
                                signature = "",
                                docKey = docKey,
                                transHeader = new
                                {
                                    txDate = saleModel.IncomeDate.ToString("yyyy-MM-dd"),
                                    ledgerDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                    storeCode = shopExt.CrmShopCode,
                                    tillId = "01",
                                    docNo = docNo,
                                    voidDocNo = srcDocNo
                                },
                                salesTotal = new
                                {
                                    cashier = "11",
                                    netQty = saleModel.IncomeCount,
                                    netAmount = saleModel.IncomeAmount,
                                    extendParameter = "AT,K",
                                    calculateVipBonus = "0"
                                },
                                salesItem = new List<object> {
                                    new {
                                        salesLineNumber = 1,
                                        itemCode = shopExt.ItemCode,
                                        itemOrgId = shopExt.ItemOrgID,
                                        itemLotNum="*",
                                        inventoryType=0,
                                        qty=saleModel.IncomeCount,
                                        itemDiscountLess=0.0,
                                        totalDiscountLess=0.0,
                                        netAmount = saleModel.IncomeAmount,
                                        extendParameter =  "AT,K"
                                    }
                                },
                                salesTender = new List<object> {
                                    new {
                                        baseCurrencyCode="RMB",
                                        tenderCode="CH",
                                        payAmount = saleModel.IncomeAmount,
                                        baseAmount =  saleModel.IncomeAmount,
                                        excessAmount=0.0,
                                        extendParameter="-ATK"
                                    }
                                }
                            };
                            var sale_param_str = Newtonsoft.Json.JsonConvert.SerializeObject(sale_param);
                            if (saleModel.Status != 1)
                            {
                                // 撤销
                                var sale_param_ref = new
                                {
                                    apiKey = HttpUtil.ApiKey,
                                    signature = "",
                                    docKey = docKey,
                                    transHeader = new
                                    {
                                        txDate = saleModel.IncomeDate.ToString("yyyy-MM-dd"),
                                        ledgerDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                        storeCode = shopExt.CrmShopCode,
                                        tillId = "01",
                                        docNo = docNo,
                                        voidDocNo = srcDocNo
                                    },
                                    salesTotal = new
                                    {
                                        cashier = "11",
                                        netQty = -saleModel.IncomeCount,
                                        netAmount = -saleModel.IncomeAmount,
                                        extendParameter = "AT,K",
                                        calculateVipBonus = "0"
                                    },
                                    salesItem = new List<object> {
                                    new {
                                        salesLineNumber = 1,
                                        itemCode = shopExt.ItemCode,
                                        itemOrgId = shopExt.ItemOrgID,
                                        itemLotNum="*",
                                        inventoryType=0,
                                        qty=-saleModel.IncomeCount,
                                        itemDiscountLess=0.0,
                                        totalDiscountLess=0.0,
                                        netAmount = -saleModel.IncomeAmount,
                                        extendParameter =  "AT,K"
                                    }
                                },
                                    salesTender = new List<object> {
                                    new {
                                        baseCurrencyCode="RMB",
                                        tenderCode="CH",
                                        payAmount = -saleModel.IncomeAmount,
                                        baseAmount =  -saleModel.IncomeAmount,
                                        excessAmount=0.0,
                                        extendParameter="-ATK"
                                    }
                                },
                                    orgSalesMemo = new
                                    {

                                        txDate = saleModel.IncomeDate.ToString("yyyy-MM-dd"),
                                        storeCode = shopExt.CrmShopCode,
                                        tillId = "01",
                                        docNo = srcDocNo
                                    }
                                };
                                sale_param_str = Newtonsoft.Json.JsonConvert.SerializeObject(sale_param_ref);
                            }
                            var transaction_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = mallid,
                                Method = "SalesTransaction",
                                Args = new List<string> { sale_param_str }
                            });
                            if (transaction_res.Code != 1)
                            {
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    MallID = mallid,
                                    SyncResult = false,
                                    SyncStatus = Enum.LD.SyncStatus.Fail,
                                    ErrLog = $"上传消费数据失败，原因{transaction_res.Message}",
                                    SyncTime = DateTime.Now,
                                    McShopID = sale.ShopID,
                                    Name = sale.ShopName,
                                    SaleData = saleModel,
                                    SyncDest = Enum.LD.SyncDest.OfflineCRM,
                                    SyncType = Enum.LD.SyncType.SalesData
                                });
                                continue;
                            }
                            await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                            {
                                MallID = mallid,
                                SyncResult = true,
                                SyncStatus = Enum.LD.SyncStatus.Success,
                                SyncTime = DateTime.Now,
                                McShopID = sale.ShopID,
                                Name = sale.ShopName,
                                SaleData = saleModel,
                                SyncDest = Enum.LD.SyncDest.OfflineCRM,
                                SyncType = Enum.LD.SyncType.SalesData
                            });
                        }
                    }

                    if (lastRecord == null)
                    {
                        lastRecord = new SyncRecord
                        {
                            Module = Enum.LD.SyncModule.SaleData,
                            LastSyncTime = endTime,
                            MallID = mallid
                        };
                    }
                    else
                    {
                        lastRecord.LastSyncTime = endTime;
                    }
                    await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == mallid && e.Module == Enum.LD.SyncModule.SaleData, lastRecord, true);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError("商户业态同步异常" + ex.Message, ex);
                }
            }
        }
    }
}
