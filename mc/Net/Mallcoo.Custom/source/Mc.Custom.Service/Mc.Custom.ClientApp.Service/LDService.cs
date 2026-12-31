using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ServiceModel;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.Entity;
using Mc.Custom.Entity.LD;
using Mc.Custom.Entity.LD.V2;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service
{
    public class LDService : BaseBusiness
    {
        private MLong_CustomRepostory<SyncRecord> syncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SyncRecord>>();
        private MLong_CustomRepostory<CrmShopExt> crmShopExtRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CrmShopExt>>();


        private MLong_CustomRepostory<CrmDataSyncLog> crmShopSyncLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CrmDataSyncLog>>();
        private MLong_CustomRepostory<CommercialTypeShip> commercialTypeShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CommercialTypeShip>>();
        private MLong_CustomRepostory<ShopFloorShip> shopFloorShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopFloorShip>>();
        private static MLong_CustomRepostory<MallRelationShip> mallRelationShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<MallRelationShip>>();



        public async Task LD_ShopSyncJob()
        {
            await doService(Task.Run(async () =>
            {
                // 同步的商场配置
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel && e.MallScope == Enum.MallScopeName.LD);
                if (mallships.Count == 0)
                {
                    return;
                }

                foreach (var mallship in mallships)
                {
                    if (string.IsNullOrEmpty(mallship.CrmMallID))
                    {
                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                        {
                            MallID = mallship.MallID,
                            SyncResult = false,
                            ErrLog = $"未配置商场对应的crmmallid",
                            SyncTime = DateTime.Now,
                            SyncStatus = Enum.LD.SyncStatus.Fail,
                        });
                        continue;
                    }

                    var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.Shop && e.MallID == mallship.MallID);
                    // 默认拉取一个月的数据
                    var startTime = lastRecord == null ? DateTime.Now.AddMonths(-2) : lastRecord.LastSyncTime;
                    var endTime = DateTime.Now;
                    //if (lastRecord != null)
                    //{
                    //    // 下次运行
                    //    endTime = lastRecord.LastSyncTime;
                    //}

                    try
                    {
                        #region 商户信息同步
                        var shoplist_res = Mc.MallCardHelper.MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                        {
                            MallID = mallship.MallID,
                            Method = "LDShopList",
                            Args = new List<string> { startTime.ToString("yyyy/MM/dd HH:mm:ss"), mallship.CrmMallID }
                        });
                        if (shoplist_res.Code != 1)
                        {
                            continue;
                        }

                        var shopList = shoplist_res.Data.Response.GetXmlInnerText().GetJsonString("ContractData").ToJsonObject<List<JYShopModel>>();
                        if (shopList != null)
                        {
                            foreach (var shop in shopList)
                            {
                                if (shop.Propertyid != mallship.CrmMallID)
                                {
                                    continue;
                                }

                                // 一级业态存在 二级业态不存在 取默认值
                                if (string.IsNullOrEmpty(shop.SubCommercialTypeName) && !string.IsNullOrEmpty(shop.CommercialTypeName))
                                {
                                    var default_comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == shop.CommercialTypeName);
                                    if (default_comm_ship != null)
                                        shop.SubCommercialTypeName = default_comm_ship.Crm_Second_Code;
                                }

                                #region 一级业态或者二级业态不存在的数据不同步
                                if (string.IsNullOrEmpty(shop.SubCommercialTypeName) || string.IsNullOrEmpty(shop.CommercialTypeName))
                                {
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        CrmShopCode = shop.contractid,
                                        SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                        MallID = mallship.MallID,
                                        SyncStatus = Enum.LD.SyncStatus.Fail,
                                        Name = shop.accountname,
                                        SyncResult = false,
                                        IsHaveFloor = true,
                                        IsHaveCommercialType = true,
                                        ErrLog = $"商户业态不存在",
                                        SyncTime = DateTime.Now,
                                    });
                                    continue;
                                }
                                #endregion

                                var crmShop = new CrmShopModel
                                {
                                    active = shop.contractstatus == "signed" ? "1" : "0",
                                    brand = shop.brandname,
                                    floor = shop.Floor,
                                    IsHaveCommercialType = true,
                                    IsHaveFloor = true,
                                    mallId = mallship.CrmMallID,
                                    name = shop.accountname,
                                    operationType1 = shop.CommercialTypeName,
                                    operationType2 = shop.SubCommercialTypeName,
                                    storeCode = shop.contractid,
                                    storeid = shop.accountid,
                                    address = shop.unitdesc
                                };

                                #region 私有crm数据同步
                                var private_sid = "";
                                var private_mid = mallship.OfflineMallID;
                                if (private_mid != 0)
                                {
                                    var update_private_shop = new
                                    {
                                        MallID = private_mid,
                                        Name = shop.accountname,
                                        ShopType = 1,
                                        ThirdShopID = shop.contractid,
                                        Status = shop.contractstatus == "signed" ? 1 : 0,
                                        ThirdMallCategoryID = shop.SubCommercialTypeName,
                                    };
                                    var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                    {
                                        MallID = 11210,//mallship.MallID,
                                        Method = "ShopAddModify",
                                        Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                                    });
                                    if (update_private_shop_res.Code != 1)
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = shop.contractid,
                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                            MallID = mallship.MallID,
                                            PrivateMid = mallship.OfflineMallID,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                            Name = crmShop.name,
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
                                            CrmShop = crmShop,
                                            CrmShopCode = shop.contractid,
                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                            MallID = mallship.MallID,
                                            PrivateMid = mallship.OfflineMallID,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            SyncStatus = Enum.LD.SyncStatus.Success,
                                            Name = crmShop.name,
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

                                comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID && e.Crm_First_Code == crmShop.operationType1 && e.Crm_Second_Code == crmShop.operationType2);
                                // 业态信息
                                if (comm_ship == null)
                                {
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        CrmShop = crmShop,
                                        CrmShopCode = shop.contractid,
                                        MallID = mallship.MallID,
                                        IsHaveFloor = crmShop.IsHaveFloor,
                                        PrivateMid = mallship.OfflineMallID,
                                        IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                        Name = crmShop.name,
                                        SyncResult = false,
                                        SyncStatus = Enum.LD.SyncStatus.Fail,
                                        ErrLog = $"crm一级业态编码{crmShop.operationType1}，二级业态编码{crmShop.operationType2}，猫酷中无匹配的业态",
                                        SyncTime = DateTime.Now,
                                        MallScope = Enum.MallScopeName.LD
                                    });
                                    continue;
                                }

                                // 楼层处理
                                var shopFloors = new List<ShopFloor>();
                                if (!string.IsNullOrEmpty(crmShop.floor))
                                {
                                    crmShop.Floors = new List<Floor> {
                                    new Floor {
                                        FloorName = crmShop.floor,
                                        DoorNo = crmShop.address
                                    }
                                };
                                }

                                #region 商户楼层信息
                                if (crmShop.Floors != null && crmShop.Floors.Count > 0)
                                {
                                    crmShop.Floors.ForEach(e =>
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


                                    var floors = crmShop.Floors.Select(e => e.FloorName).ToList();
                                    var floorShips = await shopFloorShipRepository.GetListAsync(e => e.MallID == mallship.MallID
                                        && floors.Contains(e.Crm_Floor_Name));
                                    if (floorShips != null)
                                    {
                                        shopFloors = floorShips.Select(e => new ShopFloor
                                        {
                                            FloorID = e.Mallcoo_Floor_ID,
                                            FloorName = e.Mallcoo_Floor_Name,
                                            DoorNo = crmShop.Floors.FirstOrDefault(f => f.FloorName == e.Crm_Floor_Name)?.DoorNo ?? ""
                                        }).ToList();
                                    }
                                }
                                #endregion
                                // 查询商户是否存在
                                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                                {
                                    MallID = mallship.MallID,
                                    ShopCode = private_sid
                                });
                                //#region 获取拼音
                                //bool isContainsChineseLetter = Mc.Web.Util.Common.IsContainsChineseLetter(crmShop.name);
                                //string py = Mc.Web.Util.Common.ConvertChineseToPinyin(crmShop.name, false, isContainsChineseLetter);
                                //var shoppNamePinyin = py.ToLower();
                                //#endregion
                                if (shopRes.Code == 1 && shopRes.Data != null)
                                {
                                    var updateshop_res = await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(new Mall.Service.ContractModel.UpdateShopFieldRequest
                                    {
                                        CommercialTypeID = int.Parse(comm_ship.Mallcoo_First_Code),
                                        MallID = mallship.MallID,
                                        Name = crmShop.name,
                                        ShopFloorList = (shopFloors.Count > 0 ? shopFloors.Select(e => new Mall.Service.ContractModel.ShopFloor
                                        {
                                            DoorNo = e.DoorNo,
                                            FloorID = Convert.ToInt32(e.FloorID),
                                            FloorName = e.FloorName
                                        }).ToList() : null),
                                        SubCommercialTypeID = int.Parse(comm_ship.Mallcoo_Second_Code),
                                        ShopMode = Mall.Enum.ShopMode.RealityShop,
                                        ShopType = Mall.Enum.ShopType.Noraml,
                                        Status = (Mc.Mall.Enum.Status)(int.Parse(crmShop.active)),
                                        ShopCode = private_sid,
                                        ShopID = shopRes.Data.ShopID,
                                        MainID = shopRes.Data.MainID
                                        //PinYin = shoppNamePinyin
                                    });

                                    if (updateshop_res.Code == 1)
                                    {
                                        // 更新成功
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            McShopID = updateshop_res.Data.ShopID,
                                            MallID = mallship.MallID,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            Name = crmShop.name,
                                            PrivateMid = mallship.OfflineMallID,
                                            SyncResult = true,
                                            ErrLog = "",
                                            SyncStatus = Enum.LD.SyncStatus.Success,
                                            SyncTime = DateTime.Now,
                                            MallScope = Enum.MallScopeName.LD
                                        });
                                    }
                                    else
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            McShopID = updateshop_res.Data.ShopID,
                                            MallID = mallship.MallID,
                                            PrivateMid = mallship.OfflineMallID,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            Name = crmShop.name,
                                            SyncResult = false,
                                            ErrLog = updateshop_res.Message,
                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                            SyncTime = DateTime.Now,
                                            MallScope = Enum.MallScopeName.LD
                                        });
                                    }
                                }
                                else
                                {
                                    // 不存在，新增
                                    var addshop_res = await Mc.Mall.Client.APIClient.GetInstance.AddShopField(new Mall.Service.ContractModel.AddShopFieldRequest
                                    {
                                        CommercialTypeID = int.Parse(comm_ship.Mallcoo_First_Code),
                                        MallID = mallship.MallID,
                                        Name = crmShop.name,
                                        ShopFloorList = (shopFloors.Count > 0 ? shopFloors.Select(e => new Mall.Service.ContractModel.ShopFloor
                                        {
                                            DoorNo = e.DoorNo,
                                            FloorID = Convert.ToInt32(e.FloorID),
                                            FloorName = e.FloorName
                                        }).ToList() : null),
                                        SubCommercialTypeID = int.Parse(comm_ship.Mallcoo_Second_Code),
                                        ShopMode = Mall.Enum.ShopMode.RealityShop,
                                        ShopType = Mall.Enum.ShopType.Noraml,
                                        Status = (Mc.Mall.Enum.Status)(int.Parse(crmShop.active)),
                                        ShopCode = private_sid,
                                        MainID = crmShop.storeCode
                                        //PinYin = shoppNamePinyin
                                    });
                                    if (addshop_res.Code == 1)
                                    {
                                        // 更新成功
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            PrivateMid = mallship.OfflineMallID,
                                            McShopID = addshop_res.Data.ShopID,
                                            MallID = mallship.MallID,
                                            Name = crmShop.name,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            SyncResult = true,
                                            ErrLog = "",
                                            SyncStatus = Enum.LD.SyncStatus.Success,
                                            SyncTime = DateTime.Now,
                                            MallScope = Enum.MallScopeName.LD
                                        });
                                    }
                                    else
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            MallID = mallship.MallID,
                                            PrivateMid = mallship.OfflineMallID,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            Name = crmShop.name,
                                            SyncResult = false,
                                            ErrLog = addshop_res.Message,
                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                            SyncTime = DateTime.Now,
                                            MallScope = Enum.MallScopeName.LD
                                        });
                                    }
                                }
                                #endregion
                            }
                        }

                        if (lastRecord == null)
                        {
                            lastRecord = new SyncRecord
                            {
                                Module = Enum.LD.SyncModule.Shop,
                                LastSyncTime = endTime,
                                MallID = mallship.MallID
                            };
                        }
                        else
                        {
                            lastRecord.LastSyncTime = endTime;
                        }
                        await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == lastRecord.MallID && e.Module == Enum.LD.SyncModule.Shop, lastRecord, true);
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        Mc.Util.LocalLog.GetInstance.LogError("商户信息同步异常" + ex.Message, ex);
                    }
                }
            }));
        }


        #region 销售数据同步
        /// <summary>
        /// 销售数据同步
        /// </summary>
        /// <returns></returns>
        public async Task LD_SalesDataSyncJob()
        {
            new Task(async () =>
            {
                // 同步的商场配置
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel && e.MallScope == Enum.MallScopeName.LD);
                if (mallships.Count == 0)
                {
                    return;
                }

                foreach (var mallship in mallships)
                {
                    var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.SaleData && e.MallID == mallship.MallID);
                    // 默认拉取一个月的数据
                    var startTime = lastRecord == null ? DateTime.Now.AddDays(-10) : lastRecord.LastSyncTime;
                    var endTime = DateTime.Now;
                    try
                    {
                        // 1.查询销售数据
                        var salelist_res = await Mc.Content.Service.Client.APIClient.GetInstance.GetSalesDataByTime(new Content.Service.ContractModel.Sales.Params.GetSalesDataRequest
                        {
                            MallID = mallship.MallID,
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
                                    CrmMallID = mallship.CrmMallID,
                                    MallName = sale.MallName,
                                    Reason = sale.Reason,
                                    ShopID = sale.ShopID,

                                    ShopName = sale.ShopName,
                                    Status = (int)sale.Status
                                };
                                if (saleModel.Status == 0)
                                {
                                    // 冻结不处理
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        MallID = mallship.MallID,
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
                                // 查询商户
                                var shop_Res = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest { 
                                    MallID = mallship.MallID,
                                    ShopID = sale.ShopID
                                });
                                if (shop_Res.Code != 1)
                                {
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        MallID = mallship.MallID,
                                        SyncResult = false,
                                        SyncStatus = Enum.LD.SyncStatus.Fail,
                                        ErrLog = $"商户信息不存在",
                                        SyncTime = DateTime.Now,
                                        McShopID = sale.ShopID,
                                        Name = sale.ShopName,
                                        SaleData = saleModel,
                                        SyncDest = Enum.LD.SyncDest.OfflineCRM,
                                        SyncType = Enum.LD.SyncType.SalesData
                                    });
                                    continue;
                                }
                                var docNo = $"{saleModel.MallID}{saleModel.IncomeDate.ToString("yyyyMMdd")}{saleModel.ID.ToString().PadLeft(4, '0')}";

                                var sale_param = new
                                {
                                    SaleDataId = docNo,
                                    shopid = shop_Res.Data.ShopID,
                                    contractid = shop_Res.Data.MainID,
                                    accountname = shop_Res.Data.ShopName,
                                    Propertyid = mallship.CrmMallID,
                                    saledate = saleModel.IncomeDate.ToString("yyyy/MM/dd"),
                                    saleamt = (saleModel.Status != 1 ? -1 : 1) * saleModel.IncomeAmount,
                                    salecount = saleModel.IncomeCount,
                                    salestatus = saleModel.Status != 1 ? "Update" : "New",
                                };
                                var sync_res = Mc.MallCardHelper.MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                                {
                                    MallID = mallship.MallID,
                                    Method = "LDSyncSaleData",
                                    Args = new List<string> { DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), JsonConvert.SerializeObject(sale_param) }
                                });
                                if(sync_res.Code == -1)
                                {
                                    return;
                                }
                                var ret_status = sync_res.Data.Response.GetXmlInnerText().ToLower().GetJsonString("status");
                                if (ret_status != "1")
                                {
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        MallID = mallship.MallID,
                                        SyncResult = false,
                                        SyncStatus = Enum.LD.SyncStatus.Fail,
                                        ErrLog = $"上传消费数据失败，原因{sync_res.Message}",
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
                                    MallID = mallship.MallID,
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
                                MallID = mallship.MallID
                            };
                        }
                        else
                        {
                            lastRecord.LastSyncTime = endTime;
                        }
                        await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == mallship.MallID && e.Module == Enum.LD.SyncModule.SaleData, lastRecord, true);
                    }
                    catch (Exception ex)
                    {
                        Mc.Util.LocalLog.GetInstance.LogError("商户销售同步异常" + ex.Message, ex);
                    }
                }
            }).Start();
        }

        /// <summary>
        /// 重新同步
        /// </summary>
        /// <returns></returns>
        public async Task LD_RetrySalesDataSyncJob()
        {
            new Task(async () =>
            {
                // 获取配置的商场
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel && e.MallScope == Enum.MallScopeName.LD);
                if (mallships.Count == 0)
                {
                    return;
                }
                var config_online_mallids = mallships.Select(e => e.MallID).ToList();
                var reSyncList = await crmShopSyncLogRepository.GetListAsync(Builders<CrmDataSyncLog>.Filter.Where(e => e.SyncStatus == Enum.LD.SyncStatus.Doing
                    && config_online_mallids.Contains(e.MallID) && e.SyncType == Enum.LD.SyncType.SalesData), sort: Builders<CrmDataSyncLog>.Sort.Descending(e => e.SyncTime), limit: 200);
                if (reSyncList.Count == 0)
                {
                    return;
                }
                foreach (var syncData in reSyncList)
                {
                    #region 销售数据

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

                    // 查询商户
                    var shop_Res = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                    {
                        MallID = syncData.MallID,
                        ShopID = saleModel.ShopID
                    });
                    if (shop_Res.Code != 1)
                    {
                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                        {
                            MallID = syncData.MallID,
                            SyncResult = false,
                            SyncStatus = Enum.LD.SyncStatus.Fail,
                            ErrLog = $"商户信息不存在",
                            SyncTime = DateTime.Now,
                            McShopID = shop_Res.Data.ShopID,
                            Name = shop_Res.Data.ShopName,
                            SaleData = saleModel,
                            SyncDest = Enum.LD.SyncDest.OfflineCRM,
                            SyncType = Enum.LD.SyncType.SalesData
                        });
                        continue;
                    }
                    var docNo = $"{saleModel.MallID}{saleModel.IncomeDate.ToString("yyyyMMdd")}{saleModel.ID.ToString().PadLeft(4, '0')}";

                    var sale_param = new
                    {
                        SaleDataId = docNo,
                        shopid = shop_Res.Data.ShopID,
                        contractid = shop_Res.Data.MainID,
                        accountname = shop_Res.Data.ShopName,
                        Propertyid = syncData.SaleData.CrmMallID,
                        saledate = saleModel.IncomeDate.ToString("yyyy/MM/dd"),
                        saleamt = (saleModel.Status != 1 ? -1 : 1) * saleModel.IncomeAmount,
                        salecount = saleModel.IncomeCount,
                        salestatus = saleModel.Status != 1 ? "Update" : "New",
                    };
                    var sync_res = Mc.MallCardHelper.MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                    {
                        MallID = syncData.MallID,
                        Method = "LDSyncSaleData",
                        Args = new List<string> { DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), JsonConvert.SerializeObject(sale_param) }
                    });

                    var ret_status = sync_res.Data.Response.GetXmlInnerText().GetJsonString("Status");
                    if (ret_status != "1")
                    {
                        syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}上传消费数据失败，原因{sync_res.Data.Response.GetXmlInnerText().GetJsonString("Message")}";
                        syncData.SyncResult = false;
                        syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                        await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                        continue;
                    }
                    syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}同步成功";
                    syncData.SyncResult = true;
                    syncData.SyncStatus = Enum.LD.SyncStatus.Success;
                    await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                    #endregion
                }
            }).Start();
        }
        #endregion
    }
}
