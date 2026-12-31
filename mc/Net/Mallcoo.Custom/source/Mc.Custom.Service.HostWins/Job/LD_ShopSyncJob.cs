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
    /// 商户同步服务
    /// </summary>
    public class LD_ShopSyncJob : IJob
    {
        private SyncRecordRepository syncRecordRepository => RepositoryContainer.Resolve<SyncRecordRepository>();
        private CrmShopSyncLogRepository crmShopSyncLogRepository => RepositoryContainer.Resolve<CrmShopSyncLogRepository>();
        private CrmShopExtRepository crmShopExtRepository => RepositoryContainer.Resolve<CrmShopExtRepository>();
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
            Mc.Util.LocalLog.GetInstance.LogInfo($"商户信息同步-{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");

            // 获取配置的商场
            var config_mallids = new List<long>() {  };
            var config_private_mallids = new List<long>() {  };
            var config_offline_mallids = new List<string>() { };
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
                    config_private_mallids.Add(Convert.ToInt64(mallids[1]));
                    config_offline_mallids.Add(mallids[2]);
                    if (mallids.Length == 3)
                        sync_saledata_mallids.Add(1);
                    else
                        sync_saledata_mallids.Add(Convert.ToInt32(mallids[3]));
                });
            }

            foreach (var mallid in config_mallids)
            {
                var item_index = config_mallids.IndexOf(mallid);
                var offline_mid = config_offline_mallids[item_index];
                if (string.IsNullOrEmpty(offline_mid))
                {
                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                    {
                        MallID = mallid,
                        SyncResult = false,
                        ErrLog = $"未配置商场对应的crmmallid",
                        SyncTime = DateTime.Now,
                        SyncStatus = Enum.LD.SyncStatus.Fail,
                    });
                    continue;
                }

                var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.Shop && e.MallID == mallid);
                // 默认拉取一个月的数据
                var startTime = DateTime.Now.AddMonths(-6);
                if (lastRecord == null)
                {
                    // 首次执行,自定义执行的时间
                    var month_mallid_res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest {
                        MallID = mallid,
                        ConfigKey = "Sync_Shop_First_Time_Month"
                    });
                    if(month_mallid_res.Code == 1 || month_mallid_res.Data != null)
                    {
                        
                        startTime = DateTime.Now.AddMonths(-Convert.ToInt32(month_mallid_res.Data.ConfigValue));
                    }
                }
               
                var endTime = DateTime.Now;
                if (lastRecord != null)
                {
                    // 下次运行
                    startTime = lastRecord.LastSyncTime;
                }
                if (endTime.Subtract(startTime).TotalDays > 16)
                {
                    endTime = startTime.AddDays(15);
                }
                // 商户同步时间
                var syncD = sync_saledata_mallids[item_index];
                if (syncD != 1 && syncD != 0)
                {
                    // 此时为同步的周期(分钟)
                    if (lastRecord.LastSyncTime.AddMinutes(syncD) < DateTime.Now)
                    {
                        continue;
                    }
                }

                try
                {
                    #region 商户信息同步
                    var shoplist_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = mallid,
                        Method = "GetStoreInfo",
                        Args = new List<string> { startTime.ToString("yyyy-MM-dd HH:mm:ss"), endTime.ToString("yyyy-MM-dd HH:mm:ss") }
                    });
                    if (shoplist_res.Code != 1)
                    {
                        continue;
                    }

                    var shopList = shoplist_res.Data.GetJsonString("storeList").ToJsonObject<List<CrmShopModel>>();

                    // 新增商户状态设置
                    var add_status = "1";
                    var add_status_res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                    {
                        MallID = mallid,
                        ConfigKey = "Add_Shop_Init_Status"
                    });
                    if (add_status_res.Code == 1 || add_status_res.Data != null)
                    {
                        add_status = add_status_res.Data.ConfigValue;
                    }


                    foreach (var shop in shopList)
                    {
                        if (shop.mallId != offline_mid && offline_mid != "no")
                        {
                            continue;
                        }
                        if (shop.IsHaveCommercialType)
                        {
                            // 一级业态存在 二级业态不存在 取默认值
                            if (string.IsNullOrEmpty(shop.operationType2) && !string.IsNullOrEmpty(shop.operationType1))
                            {
                                var default_comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallid
                                    && e.Crm_First_Code == shop.operationType1);
                                if (default_comm_ship != null)
                                    shop.operationType2 = default_comm_ship.Crm_Second_Code;
                            }

                            #region 一级业态或者二级业态不存在的数据不同步
                            if (string.IsNullOrEmpty(shop.operationType2) || string.IsNullOrEmpty(shop.operationType1))
                            {
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    CrmShop = shop,
                                    CrmShopCode = shop.storeCode,
                                    SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                    MallID = mallid,
                                    SyncStatus = Enum.LD.SyncStatus.Fail,
                                    Name = shop.name,
                                    SyncResult = false,
                                    IsHaveFloor = shop.IsHaveFloor,
                                    IsHaveCommercialType = shop.IsHaveCommercialType,
                                    ErrLog = $"erp商户业态不存在,一级业态:{shop.operationType1}，二级业态:{shop.operationType2}",
                                    SyncTime = DateTime.Now,
                                });
                                continue;
                            }
                            #endregion
                        }


                        #region 私有crm数据同步
                        var private_sid = "";
                        var private_mid = config_private_mallids[item_index];
                        if (private_mid != 0)
                        {
                            var update_private_shop = new
                            {
                                MallID = private_mid,
                                Name = shop.name,
                                ShopType = 1,
                                ThirdShopID = shop.storeCode,
                                Status = shop.active,
                                ThirdMallCategoryID = shop.operationType2,
                            };
                            var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = mallid,
                                Method = "ShopAddModify",
                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                            });
                            if (update_private_shop_res.Code != 1)
                            {
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    CrmShop = shop,
                                    CrmShopCode = shop.storeCode,
                                    SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                    MallID = mallid,
                                    IsHaveFloor = shop.IsHaveFloor,
                                    IsHaveCommercialType = shop.IsHaveCommercialType,
                                    SyncStatus = Enum.LD.SyncStatus.Fail,
                                    Name = shop.name,
                                    SyncResult = false,
                                    ErrLog = $"私有crm同步失败,原因:{update_private_shop_res.Message}",
                                    SyncTime = DateTime.Now,
                                });
                                continue;
                            }
                            else
                            {
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    CrmShop = shop,
                                    CrmShopCode = shop.storeCode,
                                    SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                    MallID = mallid,
                                    IsHaveFloor = shop.IsHaveFloor,
                                    IsHaveCommercialType = shop.IsHaveCommercialType,
                                    SyncStatus = Enum.LD.SyncStatus.Success,
                                    Name = shop.name,
                                    SyncResult = true,
                                    ErrLog = $"{update_private_shop_res.Message}",
                                    SyncTime = DateTime.Now,
                                });
                            }
                            private_sid = update_private_shop_res.Data;
                        }
                        #endregion

                        #region 线上CRM数据同步
                        CommercialTypeShip comm_ship = null;
                        if (shop.IsHaveCommercialType)
                        {
                            comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallid && e.Crm_First_Code == shop.operationType1 && e.Crm_Second_Code == shop.operationType2);
                            // 业态信息
                            if (comm_ship == null)
                            {
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    CrmShop = shop,
                                    CrmShopCode = shop.storeCode,
                                    MallID = mallid,
                                    IsHaveFloor = shop.IsHaveFloor,
                                    IsHaveCommercialType = shop.IsHaveCommercialType,
                                    Name = shop.name,
                                    SyncResult = false,
                                    SyncStatus = Enum.LD.SyncStatus.Fail,
                                    ErrLog = $"crm一级业态编码{shop.operationType1}，二级业态编码{shop.operationType2}，猫酷中无匹配的业态",
                                    SyncTime = DateTime.Now,
                                });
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
                                var floorShips = await shopFloorShipRepository.GetListAsync(e => e.MallID == mallid && floors.Contains(e.Crm_Floor_Name));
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
                        var param_update = Newtonsoft.Json.JsonConvert.SerializeObject(update_obj_shop, 
                            Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                        var updateshop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = mallid,
                            Method = "UpdateShop",
                            Args = new List<string> { param_update }
                        });
                        var errorLog = updateshop_res.Message;
                        var isOk = false;
                        if (updateshop_res.Code == 1)
                        {
                            var updateshopObj = updateshop_res.Data.ToJsonObject<OPAPIResponse<UpdateShopResponseModel>>();
                            errorLog = updateshopObj.Message;
                            if (updateshopObj.Code == 1)
                            {
                                // 更新成功
                                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                {
                                    CrmShop = shop,
                                    CrmShopCode = shop.storeCode,
                                    McShopID = updateshopObj.Data.McShopID,
                                    MallID = mallid,
                                    IsHaveFloor = shop.IsHaveFloor,
                                    IsHaveCommercialType = shop.IsHaveCommercialType,
                                    Name = shop.name,
                                    SyncResult = true,
                                    ErrLog = "",
                                    SyncStatus = Enum.LD.SyncStatus.Success,
                                    SyncTime = DateTime.Now,
                                });
                                // 货号更新
                                if (sync_saledata_mallids[item_index] == 1)
                                {
                                    await crmShopExtRepository.FindOneAndUpdateAsync(Builders<CrmShopExt>.Filter.Where(e => e.CrmShopCode == shop.storeCode),
                                        Builders<CrmShopExt>.Update.Set(e => e.MallID, mallid).Set(e => e.McShopID, updateshopObj.Data.McShopID));
                                }
                                isOk = true;
                            }
                            else if (updateshopObj.Code == 20)
                            {
                                var add_obj_shop = new OpenShopModel
                                {
                                    DevShopID = shop.storeCode,
                                    CrmShopID = (string.IsNullOrEmpty(private_sid) ? null : private_sid),
                                    Name = HttpUtility.UrlEncode(shop.name),
                                    CommercialTypeID = comm_ship?.Mallcoo_First_Code,
                                    SubCommercialTypeID = comm_ship?.Mallcoo_Second_Code,
                                    ShopType = "1",
                                    Status = (add_status == "0" ? add_status : shop.active),
                                    ShopFloorList = (shopFloors.Count > 0 ? shopFloors : null)
                                };
                                var param_add = Newtonsoft.Json.JsonConvert.SerializeObject(add_obj_shop, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                                var addshop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                {
                                    MallID = mallid,
                                    Method = "CreateShop",
                                    Args = new List<string> { param_add }
                                });
                                var addshopObj = addshop_res.Data.ToJsonObject<OPAPIResponse<UpdateShopResponseModel>>();
                                if (addshopObj.Code == 1)
                                {
                                    // 更新成功
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        CrmShop = shop,
                                        CrmShopCode = shop.storeCode,
                                        McShopID = addshopObj.Data.McShopID,
                                        MallID = mallid,
                                        Name = shop.name,
                                        IsHaveFloor = shop.IsHaveFloor,
                                        IsHaveCommercialType = shop.IsHaveCommercialType,
                                        SyncResult = true,
                                        ErrLog = "",
                                        SyncStatus = Enum.LD.SyncStatus.Success,
                                        SyncTime = DateTime.Now,
                                    });
                                    // 货号更新
                                    await crmShopExtRepository.FindOneAndUpdateAsync(Builders<CrmShopExt>.Filter.Where(e => e.CrmShopCode == shop.storeCode),
                                        Builders<CrmShopExt>.Update.Set(e => e.MallID, mallid).Set(e => e.McShopID, addshopObj.Data.McShopID));
                                    isOk = true;
                                }
                                errorLog = addshopObj.Message;
                            }
                        }
                        #endregion
                        if (!isOk)
                        {
                            // 更新成功
                            await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                            {
                                CrmShop = shop,
                                CrmShopCode = shop.storeCode,
                                MallID = mallid,
                                IsHaveFloor = shop.IsHaveFloor,
                                IsHaveCommercialType = shop.IsHaveCommercialType,
                                Name = shop.name,
                                SyncStatus = Enum.LD.SyncStatus.Fail,
                                SyncResult = false,
                                ErrLog = errorLog,
                                SyncTime = DateTime.Now,
                            });
                        }
                    }

                    if (lastRecord == null)
                    {
                        lastRecord = new SyncRecord
                        {
                            Module = Enum.LD.SyncModule.Shop,
                            LastSyncTime = endTime,
                            MallID = mallid
                        };
                    }
                    else
                    {
                        lastRecord.LastSyncTime = endTime;
                    }
                    await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == mallid && e.Module == Enum.LD.SyncModule.Shop, lastRecord, true);
                    #endregion
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError("商户信息同步异常" + ex.Message, ex);
                }
            }
        }
    } 
}