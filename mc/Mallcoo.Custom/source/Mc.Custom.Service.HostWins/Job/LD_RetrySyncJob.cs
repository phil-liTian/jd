using Mc.Custom.Entity.LD;
using Mc.Custom.MP.Repository;
using Mc.Custom.Service.HostWins.Model;
using Mc.Custom.Service.HostWins.Util;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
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
    /// 重新同步服务
    /// </summary>
    public class LD_RetrySyncJob : IJob
    {
        private SyncRecordRepository syncRecordRepository => RepositoryContainer.Resolve<SyncRecordRepository>();
        private CrmShopExtRepository crmShopExtRepository => RepositoryContainer.Resolve<CrmShopExtRepository>();
        private CrmShopSyncLogRepository crmShopSyncLogRepository => RepositoryContainer.Resolve<CrmShopSyncLogRepository>();
        private CommercialTypeShipRepository commercialTypeShipRepository => RepositoryContainer.Resolve<CommercialTypeShipRepository>();
        private ShopFloorShipRepository shopFloorShipRepository => RepositoryContainer.Resolve<ShopFloorShipRepository>();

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
            Mc.Util.LocalLog.GetInstance.LogInfo($"数据重新同步-{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");

            //var reSyncList = await crmShopSyncLogRepository.GetListAsync(e => e.SyncStatus == Enum.LD.SyncStatus.Doing);
            var reSyncList = await crmShopSyncLogRepository.GetListAsync(CrmShopSyncLogRepository.Filter.Where(e => e.SyncStatus == Enum.LD.SyncStatus.Doing),
                sort: CrmShopSyncLogRepository.Sort.Descending(e => e.SyncTime), limit: 200);
            if (reSyncList.Count == 0)
            {
                return;
            }
            // 获取配置的商场
            var config_online_mallids = new List<long>() { 11224 };
            var config_private_mallids = new List<long>() { 11224 };
            var config_offline_mallids = new List<string>() { "000010" };
            // 此处的配置是 线上crm#私有crm#线下crm,线上crm#私有crm#线下crm,线上crm#私有crm#线下crm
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
                });
            }

            foreach (var syncData in reSyncList)
            {
                #region 销售数据
                if (syncData.SyncType == Enum.LD.SyncType.SalesData)
                {
                    var saleModel = syncData.SaleData;
                    if (saleModel.Status == 0)
                    {
                        // 冻结不处理
                        syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}消费信息已冻结不同步";
                        syncData.SyncResult = false;
                        syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                        await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                        continue;
                    }
                    // 部分数据更新时间
                    if(saleModel.IncomeDate<new DateTime(2020,1,14))
                    {
                        #region 特殊时间段梳理
                        if (saleModel.IncomeDate <= new DateTime(2000, 1, 1))
                        {
                            syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}无效销售时间";
                            syncData.SyncResult = false;
                            syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                            await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                            continue;
                        } 
                        #endregion
                        // 1.查询销售数据
                        var salelist_res = await Mc.Content.Service.Client.APIClient.GetInstance.GetSalesDataByTime(new Content.Service.ContractModel.Sales.Params.GetSalesDataRequest
                        {
                            MallID = saleModel.MallID,
                            StartTime = saleModel.IncomeDate.AddHours(-1),
                            EndTime = new DateTime(2020, 1, 14)
                        });
                        if (salelist_res.Code != 0 && salelist_res.Data != null)
                        {
                            var currsale = salelist_res.Data.FirstOrDefault(e => e.ID == saleModel.ID);
                            if (currsale != null)
                            {
                                saleModel.IncomeDate = currsale.IncomeDate;
                            }
                        }
                    }
                    if(saleModel.IncomeCount == 0){
                        syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}无效的数量0";
                        syncData.SyncResult = false;
                        syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                        await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                        continue;
                    }
                    // 根据shopid 查询货号等信息
                    var shopExt = await crmShopExtRepository.GetAsync(CrmShopExtRepository.Filter.Where(e => e.McShopID == saleModel.ShopID),
                            sort: CrmShopExtRepository.Sort.Descending(e => e.ID));
                    if (shopExt == null)
                    {
                        syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}未匹配到该商户的货号信息";
                        syncData.SyncResult = false;
                        syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                        await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                        continue;
                    }
                    
                    var docKey = $"{saleModel.MallID}{saleModel.ID.ToString().PadLeft(5, '0')}";
                    var docNo = $"{saleModel.MallID}{saleModel.IncomeDate.ToString("yyyyMMdd")}{saleModel.ID.ToString().PadLeft(4, '0')}";
                    var srcDocNo = "";
                    docKey = docNo;
                    if (saleModel.Status != 1)
                    {
                        srcDocNo = docNo;
                        docNo += "def";
                        docKey += "def";
                    }
                    var sale_param = new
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
                        MallID = saleModel.MallID,
                        Method = "SalesTransaction",
                        Args = new List<string> { sale_param_str }
                    });
                    if (transaction_res.Code != 1)
                    {
                        syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}上传消费数据失败，原因{transaction_res.Message}";
                        syncData.SyncResult = false;
                        syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                        await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                        continue;
                    }
                    syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}{transaction_res.Message}";
                    syncData.SyncResult = true;
                    syncData.SyncStatus = Enum.LD.SyncStatus.Success;
                    await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                }
                #endregion

                #region 商户数据
                if (syncData.SyncType == Enum.LD.SyncType.Shop)
                {
                    var item_index = config_online_mallids.IndexOf(syncData.MallID);
                    var shop = syncData.CrmShop;
                    #region 业态判断
                    if (shop.IsHaveCommercialType)
                    {
                        // 一级业态存在 二级业态不存在 取默认值
                        if (string.IsNullOrEmpty(shop.operationType2) && !string.IsNullOrEmpty(shop.operationType1))
                        {
                            var default_comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == syncData.MallID
                                && e.Crm_First_Code == shop.operationType1);
                            if (default_comm_ship != null)
                                shop.operationType2 = default_comm_ship.Crm_Second_Code;
                        }

                        if (string.IsNullOrEmpty(shop.operationType2) || string.IsNullOrEmpty(shop.operationType1))
                        {
                            syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}erp商户业态不存在,一级业态:{shop.operationType1}，二级业态:{shop.operationType2}";
                            syncData.SyncResult = false;
                            syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                            await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                            continue;
                        }
                    }

                    #endregion

                    #region 私有crm数据同步
                    var private_sid = "";
                    var parvate_mid = config_private_mallids[item_index];
                    if (parvate_mid > 0)
                    {
                        var update_private_shop = new
                        {
                            MallID = config_private_mallids[item_index],
                            Name = shop.name,
                            ShopType = 1,
                            ThirdShopID = shop.storeCode,
                            Status = 1,
                            ThirdMallCategoryID = shop.operationType2,
                        };
                        var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = syncData.MallID,
                            Method = "ShopAddModify",
                            Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                        });
                        if (update_private_shop_res.Code != 1)
                        {
                            syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}私有crm同步失败,原因:{update_private_shop_res.Message}";
                            syncData.SyncResult = false;
                            syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                            await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                            continue;
                        }
                        private_sid = update_private_shop_res.Data;
                    }
                    #endregion


                    #region 线上CRM数据同步

                    var isOk = false;
                    var errorLog = "";
                    try
                    {
                        // 业态信息
                        CommercialTypeShip comm_ship = null;
                        if (shop.IsHaveCommercialType)
                        {
                            comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == syncData.MallID && e.Crm_First_Code == shop.operationType1 && e.Crm_Second_Code == shop.operationType2);
                            if (comm_ship == null)
                            {
                                syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}crm一级业态编码{shop.operationType1}，二级业态编码{shop.operationType2}，猫酷中无匹配的业态";
                                syncData.SyncResult = false;
                                syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                                await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                                continue;
                            }
                        }

                        // 楼层处理
                        var shopFloors = new List<ShopFloor>();
                        if (!string.IsNullOrEmpty(shop.floor))
                        {
                            shop.Floors = new List<Floor> {
                                        new Floor {
                                            FloorName = shop.floor,
                                            DoorNo = shop.address
                                        }
                                    };
                        }

                        if (shop.IsHaveFloor)
                        {
                            #region 商户楼层信息
                            if (shop.Floors != null && shop.Floors.Count > 0)
                            {
                                shop.Floors.ForEach(e =>
                                {
                                    // 去掉铺位号中文
                                    if (!string.IsNullOrEmpty(e.DoorNo))
                                    {
                                        // 中文修改成“”
                                        if (ValidateUtil.IsHasCH(e.DoorNo))
                                            e.DoorNo = "";
                                    }
                                    else
                                        e.DoorNo = "";
                                });


                                var floors = shop.Floors.Select(e => e.FloorName).ToList();
                                var floorShips = await shopFloorShipRepository.GetListAsync(e => e.MallID == syncData.MallID && floors.Contains(e.Crm_Floor_Name));
                                if (floorShips != null)
                                {
                                    shopFloors = floorShips.Select(e => new ShopFloor
                                    {
                                        FloorID = e.Mallcoo_Floor_ID,
                                        FloorName = e.Mallcoo_Floor_Name,
                                        DoorNo = shop.Floors.FirstOrDefault(f => f.FloorName == e.Crm_Floor_Name)?.DoorNo ?? ""
                                    }).ToList();
                                }
                            }
                            #endregion
                        }

                        var update_obj_shop = new OpenShopModel
                        {
                            DevShopID = shop.storeCode,
                            CrmShopID = (string.IsNullOrEmpty(private_sid) ? null : private_sid),
                            Name = HttpUtility.UrlEncode(shop.name),
                            CommercialTypeID = comm_ship?.Mallcoo_First_Code,
                            SubCommercialTypeID = comm_ship?.Mallcoo_Second_Code,
                            ShopType = "1",
                            Status = shop.active,
                            ShopFloorList = (shopFloors.Count > 0 ? shopFloors : null)
                        };
                        var param_update = Newtonsoft.Json.JsonConvert.SerializeObject(update_obj_shop, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                        var updateshop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = syncData.MallID,
                            Method = "UpdateShop",
                            Args = new List<string> { param_update }
                        });
                        errorLog = updateshop_res.Message;
                        if (updateshop_res.Code == 1)
                        {
                            var updateshopObj = updateshop_res.Data.ToJsonObject<OPAPIResponse<UpdateShopResponseModel>>();
                            errorLog = updateshopObj.Message;
                            if (updateshopObj.Code == 1)
                            {
                                // 更新成功
                                syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}同步成功";
                                syncData.SyncResult = true;
                                syncData.SyncStatus = Enum.LD.SyncStatus.Success;
                                await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                                // 货号更新
                                await crmShopExtRepository.FindOneAndUpdateAsync(Builders<CrmShopExt>.Filter.Where(e => e.CrmShopCode == shop.storeCode),
                                    Builders<CrmShopExt>.Update.Set(e => e.MallID, syncData.MallID).Set(e => e.McShopID, updateshopObj.Data.McShopID));
                                isOk = true;
                            }
                            else if (updateshopObj.Code == 20)
                            {
                                var addshop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                {
                                    MallID = syncData.MallID,
                                    Method = "CreateShop",
                                    Args = new List<string> { param_update }
                                });
                                var addshopObj = addshop_res.Data.ToJsonObject<OPAPIResponse<UpdateShopResponseModel>>();
                                if (addshopObj.Code == 1)
                                {
                                    // 更新成功
                                    syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}同步成功";
                                    syncData.SyncResult = true;
                                    syncData.SyncStatus = Enum.LD.SyncStatus.Success;
                                    await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                                    // 货号更新
                                    await crmShopExtRepository.FindOneAndUpdateAsync(Builders<CrmShopExt>.Filter.Where(e => e.CrmShopCode == shop.storeCode),
                                        Builders<CrmShopExt>.Update.Set(e => e.MallID, syncData.MallID).Set(e => e.McShopID, addshopObj.Data.McShopID));
                                    isOk = true;
                                }
                                errorLog = addshopObj.Message;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Mc.Util.LocalLog.GetInstance.LogError("线上商户新增异常" + ex.Message, ex);
                    }
                    #endregion

                    if (!isOk)
                    {
                        // 更新失败
                        syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}同步失败，{errorLog}";
                        syncData.SyncResult = false;
                        syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                        //await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                    }
                }
                #endregion
            }
        }
    }
}