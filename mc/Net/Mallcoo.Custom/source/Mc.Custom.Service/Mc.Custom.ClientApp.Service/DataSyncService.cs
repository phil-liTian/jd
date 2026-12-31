using MallCoo.CustomApi.M.ContractModel.DTO.Base;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.DataSync;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.SGT;
using Mc.Custom.ClientApp.Service.ContractModel.Shop;
using Mc.Custom.ClientApp.Service.ServiceModel;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.Code;
using Mc.Custom.Entity;
using Mc.Custom.Entity.DataSync;
using Mc.Custom.Entity.LD;
using Mc.Custom.Entity.LD.V2;
using Mc.Custom.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using static Mc.Custom.ClientApp.Service.Report.DYCReportService;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 数据同步服务
    /// </summary>
    public class DataSyncService
    {
        private static MLong_CustomRepostory<SyncRecord> syncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SyncRecord>>();

        private static MLong_CustomRepostory<CrmDataSyncLog> crmShopSyncLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CrmDataSyncLog>>();
        private static MLong_CustomRepostory<CommercialTypeShip> commercialTypeShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CommercialTypeShip>>();
        private static MLong_CustomRepostory<ShopFloorShip> shopFloorShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopFloorShip>>();
        private static MLong_CustomRepostory<MallRelationShip> mallRelationShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<MallRelationShip>>();
        private static CommercialDataSyncLogRepostory DBCommercialSyncRepository => RepositoryContainer.Resolve<CommercialDataSyncLogRepostory>();
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();

        /// <summary>
        /// 商户数据同步
        /// </summary>
        /// <returns></returns>
        public static void ShopSyncJob(BaseMallIdRequest request)
        {
            new Task(async () =>
            {
                // 同步的商场配置
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel);
                if (request != null && request.Mallid > 0)
                {
                    mallships = mallships.Where(e => e.MallID == request.Mallid).ToList();
                }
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
                    // 默认拉取两个月的数据
                    if (mallship.Month <= 0)
                    {
                        mallship.Month = 2;
                    }
                    var startTime = lastRecord == null ? DateTime.Now.AddMonths(-mallship.Month) : lastRecord.LastSyncTime;
                    // startTime = DateTime.Now.AddMonths(-7);
                    var endTime = DateTime.Now;

                    try
                    {
                        #region 商户信息同步
                        var shoplist_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                        {
                            MallID = mallship.MallID,//mallship.MallID,
                            Method = "ShopDataList",
                            Args = new List<string> { startTime.ToString("yyyy-MM-dd HH:mm:ss"), mallship.CrmMallID }
                        });
                        if (shoplist_res.Code == -1)
                        {
                            continue;
                        }

                        if (shoplist_res.Code != 1)
                        {
                            continue;
                        }

                        var shopList = shoplist_res.Data.ToJsonObject<List<CrmShopModel>>();
                        if (shopList != null)
                        {
                            foreach (var crmShop in shopList)
                            {
                                if (crmShop.mallId != mallship.CrmMallID)
                                {
                                    continue;
                                }
                                // 中洲湾定制
                                if (mallship.MallID == 12221
                                    && (string.IsNullOrEmpty(crmShop.propertyNature) || crmShop.propertyNature != "商铺(1)"))
                                {
                                    continue;
                                }

                                // 一级业态存在 二级业态不存在 取默认值
                                if (string.IsNullOrEmpty(crmShop.operationType2) && !string.IsNullOrEmpty(crmShop.operationType1))
                                {
                                    var default_comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == crmShop.operationType1);
                                    if (default_comm_ship != null)
                                        crmShop.operationType2 = default_comm_ship.Crm_Second_Code;
                                }

                                if (string.IsNullOrEmpty(crmShop.operationType1) &&  !string.IsNullOrEmpty(crmShop.operationType2))
                                {
                                    var default_comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                    && e.Crm_Second_Code == crmShop.operationType2);
                                    if (default_comm_ship != null)
                                        crmShop.operationType1 = default_comm_ship.Crm_First_Code;
                                }

                                #region 一级业态或者二级业态不存在的数据不同步
                                if (string.IsNullOrEmpty(crmShop.operationType2) || string.IsNullOrEmpty(crmShop.operationType1))
                                {
                                    if (!mallship.HasDeafultComm)
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShopCode = crmShop.storeCode,
                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                            MallID = mallship.MallID,
                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                            Name = crmShop.name,
                                            SyncResult = false,
                                            IsHaveFloor = true,
                                            IsHaveCommercialType = true,
                                            ErrLog = $"商户业态不存在",
                                            SyncTime = DateTime.Now,
                                        });
                                        continue;
                                    }
                                }
                                #endregion

                                if (string.IsNullOrEmpty(crmShop.OldStoreCode))
                                {
                                    crmShop.OldStoreCode = crmShop.storeCode;
                                }

                                // 查询商户是否存在（修改成根据商户主数据编号查询）
                                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                                {
                                    MallID = mallship.MallID,
                                    MainID = crmShop.OldStoreCode,
                                    IsIgoredStatus=true,
                                });

                                var private_sid = "";
                                if (shopRes.Code == 1 && shopRes.Data != null)
                                {
                                    private_sid = shopRes.Data.ShopCode;
                                    if (string.IsNullOrEmpty(private_sid))
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                            MallID = mallship.MallID,
                                            PrivateMid = mallship.OfflineMallID,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                            Name = crmShop.name,
                                            SyncResult = false,
                                            ErrLog = $"私有crm同步失败,原因:MP未维护商户外部编号",
                                            SyncTime = DateTime.Now,
                                        });
                                        continue;
                                    }
                                }
                                #region 私有crm数据同步
                                var private_mid = mallship.OfflineMallID;
                                if (private_mid != 0)
                                {
                                    if(!crmShop.IsHaveCommercialType && crmShop.useMpSecondCommercialType && shopRes.Data != null)
                                    {
                                        crmShop.operationType2 = shopRes.Data.SubCommercialTypeID.ToString();
                                    }
                                    var update_private_shop = new
                                    {
                                        ShopID = private_sid,
                                        MallID = private_mid,
                                        Name = crmShop.name,
                                        ShopType = 1,
                                        ThirdShopID = crmShop.storeCode,
                                        Status = crmShop.active,
                                        Address = crmShop.address,
                                        ThirdMallCategoryID = crmShop.operationType2.DefaultVal(mallship.ThirdMallCategoryID),
                                    };
                                    var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                    {
                                        MallID = mallship.MallID,//mallship.MallID,
                                        Method = "ShopAddModify",
                                        Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                                    });
                                    if (update_private_shop_res.Code != 1)
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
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
                                            CrmShopCode = crmShop.storeCode,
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
                                    if (!mallship.HasDeafultComm)
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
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

                                    comm_ship = new CommercialTypeShip
                                    {
                                        Mallcoo_First_Code = mallship.CommercialTypeID.HasValue ? mallship.CommercialTypeID.Value.ToString() : "0",
                                        Mallcoo_Second_Code = mallship.SubCommercialTypeID.HasValue ? mallship.SubCommercialTypeID.Value.ToString() : "0"
                                    };
                                    if(shopRes.Code==1&& shopRes.Data != null)
                                    {
                                        comm_ship.Mallcoo_First_Code = shopRes.Data.CommercialTypeID+"";
                                        comm_ship.Mallcoo_Second_Code = shopRes.Data.SubCommercialTypeID + "";
                                    }
                                }

                                // 楼层处理
                                var shopFloors = new List<ShopFloor>();
                                if (crmShop.shopSpaces != null && crmShop.shopSpaces.Count > 0)
                                {
                                    crmShop.Floors = crmShop.shopSpaces.Select(e => new Floor
                                    {
                                        FloorCode = e.floorCode.DefaultVal(e.floorName),
                                        FloorName = e.floorName,
                                        DoorNo = e.unitName.DefaultVal("")
                                    }).ToList();
                                }
                                else if (!string.IsNullOrEmpty(crmShop.floor))
                                {
                                    crmShop.Floors = new List<Floor> {
                                        new Floor {
                                            FloorCode = crmShop.floor,
                                            FloorName = crmShop.floor,
                                            DoorNo = crmShop.locCodeList ?? crmShop.address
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


                                    var floorNames = crmShop.Floors.Select(e => e.FloorName).ToList();
                                    var floorCodes = crmShop.Floors.Select(e => e.FloorCode).ToList();
                                    var floorShips = await shopFloorShipRepository.GetListAsync(e => e.MallID == mallship.MallID
                                        && (floorNames.Contains(e.Crm_Floor_Name) || floorCodes.Contains(e.Crm_Floor_ID)));
                                    if (floorShips != null)
                                    {
                                        foreach (var floor in crmShop.Floors)
                                        {
                                            var floorShip = floorShips.FirstOrDefault(e => e.Crm_Floor_Name.Contains(floor.FloorName) || e.Crm_Floor_ID.Contains(floor.FloorCode));
                                            if (floorShip != null)
                                            {
                                                shopFloors.Add(new ShopFloor
                                                {
                                                    FloorID = floorShip.Mallcoo_Floor_ID,
                                                    FloorName = floorShip.Mallcoo_Floor_Name,
                                                    DoorNo = floor.DoorNo ?? ""
                                                });
                                            }
                                        }
                                        //foreach (var floorShip in floorShips)
                                        //{
                                        //    if (!shopFloors.Any(e => e.FloorID == floorShip.Mallcoo_Floor_ID))
                                        //    {
                                        //        shopFloors.Add(new ShopFloor
                                        //        {
                                        //            FloorID = floorShip.Mallcoo_Floor_ID,
                                        //            FloorName = floorShip.Mallcoo_Floor_Name,
                                        //            DoorNo = crmShop.Floors.FirstOrDefault(f => f.FloorName == floorShip.Crm_Floor_Name || f.FloorCode == floorShip.Crm_Floor_ID)?.DoorNo ?? ""
                                        //        });
                                        //    }
                                        //}
                                    }
                                }
                                #endregion

                                #region 商户街区匹配
                                int? blockID = null;
                                if (mallship.BlockRelationShips != null && !string.IsNullOrEmpty(crmShop.mallCode))
                                {
                                    var block = mallship.BlockRelationShips.FirstOrDefault(e => e.CrmBlockID == crmShop.mallCode || e.CrmBlockName == crmShop.mallCode);
                                    if (block != null)
                                    {
                                        blockID = int.Parse(block.MallBlockID);
                                    }
                                }
                                #endregion


                                //#region 获取拼音
                                //bool isContainsChineseLetter = Mc.Web.Util.Common.IsContainsChineseLetter(crmShop.name);
                                //string py = Mc.Web.Util.Common.ConvertChineseToPinyin(crmShop.name, false, isContainsChineseLetter);
                                //var shoppNamePinyin = py.ToLower();
                                //#endregion
                                var mcShopId = 0L;
                                if (shopRes.Code == 1 && shopRes.Data != null)
                                {
                                    mcShopId = shopRes.Data.ShopID;
                                    Mall.Service.ContractModel.UpdateShopFieldRequest updateShopFieldRequest = new Mall.Service.ContractModel.UpdateShopFieldRequest
                                    {
                                        CommercialTypeID = int.Parse(comm_ship.Mallcoo_First_Code),
                                        MallID = mallship.MallID,
                                        //Name = crmShop.name,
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
                                        ShopCode = private_mid == 0 ? crmShop.storeCode : private_sid,
                                        ShopID = shopRes.Data.ShopID,
                                        MainID = crmShop.storeCode,
                                        BlockID = blockID
                                        //PinYin = shoppNamePinyin
                                    };
                                    if (mallship.MallScope!= MallScopeName.Xinghe) {
                                        updateShopFieldRequest.Name = crmShop.name;
                                    }
                                    var updateshop_res = await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(updateShopFieldRequest);

                                    if (updateshop_res.Code == 1)
                                    {
                                        // 更新成功
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            McShopID = mcShopId,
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
                                            McShopID = mcShopId,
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
                                    Mc.Mall.Enum.Status shopStatus = (Mc.Mall.Enum.Status)(int.Parse(crmShop.active));
                                    if (mallship.MallID == 12888)
                                    {
                                        shopStatus = Mc.Mall.Enum.Status.Freezed;
                                    }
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
                                        Address = crmShop.address,
                                        ShopType = Mall.Enum.ShopType.Noraml,
                                        Status = shopStatus,//(Mc.Mall.Enum.Status)(int.Parse(crmShop.active)),
                                        ShopCode = private_mid == 0 ? crmShop.storeCode : private_sid,
                                        BlockID = blockID,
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
                                        mcShopId = addshop_res.Data.ShopID;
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

                                #region 商户DevShopID
                                try
                                {
                                    if (mcShopId > 0 && mallship.UseDevShopID && mallship.DevelopID > 0)
                                    {
                                        var update_result = await Mc.Custom.OpenPlatformClient.APIClient.GetInstance.UpdateThirdPartyShopCode(new OpenPlatformClient.ContractModel.AddThirdPartyShopCodeRequest
                                        {
                                            MallID = mallship.MallID,
                                            DevID = mallship.DevelopID,
                                            ShopID = mcShopId,
                                            ThirdPartyCode = crmShop.OldStoreCode
                                        });
                                        if (update_result.Code == 2)
                                        {
                                            var add_result = await Mc.Custom.OpenPlatformClient.APIClient.GetInstance.AddThirdPartyShopCode(new OpenPlatformClient.ContractModel.AddThirdPartyShopCodeRequest
                                            {
                                                MallID = mallship.MallID,
                                                DevID = mallship.DevelopID,
                                                ShopID = mcShopId,
                                                ThirdPartyCode = crmShop.OldStoreCode
                                            });
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                                #endregion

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
                        await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == lastRecord.MallID && e.Module == Enum.LD.SyncModule.Shop,
                                lastRecord, true);
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog { 
                            MallID = mallship.MallID,
                            CreateTime = DateTime.Now,
                            Exception = ex.Message,
                            StackTrace = ex.StackTrace,
                            Type = Enum.Logs.BusinessLogType.XTDShopSync,
                            TypeName = "商户同步"
                        });
                    }
                }
            }).Start();
        }


        public static void CommercialSyncJob(BaseMallIdRequest request)
        {
            new Task(async () =>
            {
                // 同步的商场配置
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel && e.IsOpenCommercialTypeAutoSync);
                if (request != null && request.Mallid > 0)
                {
                    mallships = mallships.Where(e => e.MallID == request.Mallid).ToList();
                }
                if (mallships.Count == 0)
                {
                    return;
                }

                foreach (var mallship in mallships)
                {
                    // 自动同步业态
                    var commercialResult = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = mallship.MallID,//mallship.MallID,
                        Method = "CommercialList",
                        Args = new List<string> { }
                    });
                    if (commercialResult.Code != 1)
                    {
                        continue;
                    }
                    var commercialInfoModels = commercialResult.Data.ToJsonObject<List<CommercialModel>>();
                    if (commercialInfoModels == null)
                    {
                        continue;
                    }

                    var existCategory_res = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request {
                        MallID = mallship.MallID,
                        PageIndex = 1,
                        PageSize = 1000
                    });

                    var existCategoryList = existCategory_res.Data ?? new List<Mall.Service.ContractModel.MallCategoryV2Model>();

                    foreach (var commercial in commercialInfoModels)
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(commercial.pname))
                                continue;

                            commercial.code = commercial.code.DefaultVal(commercial.name);
                            commercial.pcode = commercial.pcode.DefaultVal(commercial.pname);

                            List<CommercialDataSyncLog> syncLogs = new List<CommercialDataSyncLog>();
                            CommercialDataSyncLog syncLog1 = new CommercialDataSyncLog()
                            {
                                MallID = mallship.MallID,
                                PrivateMid = mallship.OfflineMallID,
                                CommercialCode = commercial.pcode,
                                CommercialID = commercial.pcode,
                                CommercialName = commercial.pname,
                                CommercialLevel = "1"
                            };
                            #region  一级业态


                            #region MP 业态信息
                            int parentID = 0;

                            var dataSyncLog = await DBCommercialSyncRepository.GetSyncLog(syncLog1.MallID, syncLog1.CommercialCode,"1");
                            if (dataSyncLog == null)
                            {
                                var insert = await Mc.Mall.Client.APIClient.GetInstance.InsertMallCategoryAsync(new Mall.Service.ContractModel.InsertMallCateRequest()
                                {
                                    MallID = syncLog1.MallID,
                                    Name = syncLog1.CommercialName,
                                    Order = 1
                                });
                                syncLog1.OnlineSyncStatus = insert.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                if (insert.Code == 1)
                                {
                                    parentID = insert.Data?.ID ?? 0;
                                }
                                else
                                {
                                    // 已存在
                                    var existCategory = existCategoryList.FirstOrDefault(e=>e.Name == syncLog1.CommercialName && e.ParentID == 0);
                                    parentID = existCategory?.ID ?? 0;
                                    syncLog1.OnlineSyncStatus = Enum.DataSync.DataSyncStatus.Success;
                                }
                                syncLog1.OnlineErrMsg = insert.Message;
                                syncLog1.OnlineCommercialID = parentID.ToString();
                                syncLogs.Add(syncLog1);
                                if (parentID == 0)
                                {
                                    syncLog1.OnlineSyncStatus = Enum.DataSync.DataSyncStatus.Fail;
                                    await DBCommercialSyncRepository.CreateSyncLogS(syncLogs);
                                    continue;
                                }
                            }
                            else
                            {
                                var update = await Mc.Mall.Client.APIClient.GetInstance.UpdateMallCategoryAsync(new Mall.Service.ContractModel.UpdateMallCateRequest()
                                {
                                    ID = dataSyncLog.OnlineCommercialID.ToInt(),
                                    MallID = syncLog1.MallID,
                                    Name = syncLog1.CommercialName
                                });
                                if (update.Code == 1)
                                {
                                    dataSyncLog.OnlineCommercialID = update.Data.ID.ToString();
                                    parentID = update.Data.ID;
                                }
                                
                                //更新日志表信息
                                dataSyncLog.LastSyncTime = DateTime.Now;
                                dataSyncLog.CommercialName = syncLog1.CommercialName;
                                dataSyncLog.CommercialCode = syncLog1.CommercialCode;
                                dataSyncLog.CommercialID = syncLog1.CommercialID;
                                dataSyncLog.CommercialLevel = syncLog1.CommercialLevel;
                                dataSyncLog.OnlineSyncStatus = update.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                dataSyncLog.OnlineErrMsg = update.Message;
                                await DBCommercialSyncRepository.UpdateSyncLog(dataSyncLog);
                            }
                            #endregion
                            #endregion

                            #region 二级业态
                            CommercialDataSyncLog syncLog2 = new CommercialDataSyncLog()
                            {
                                MallID = mallship.MallID,
                                PrivateMid = mallship.OfflineMallID,
                                CommercialCode = commercial.code,
                                CommercialID = commercial.code,
                                CommercialName = commercial.name,
                                CommercialLevel = "2",
                                ParentOnlineCommercialID = parentID.ToString(),
                                ParentCommercialName = commercial.pname,
                                ParentOfflineCommercialID = syncLog1.OfflineCommercialID
                            };

                            #region MP 业态信息
                            var dataSyncLog2 = await DBCommercialSyncRepository.GetSyncLog(syncLog2.MallID, syncLog2.CommercialCode,"2");
                            if (dataSyncLog2 == null)
                            {
                                var insert2 = await Mc.Mall.Client.APIClient.GetInstance.InsertMallCategoryAsync(new Mall.Service.ContractModel.InsertMallCateRequest()
                                {
                                    MallID = syncLog2.MallID,
                                    Name = syncLog2.CommercialName,
                                    Order = 1,
                                    ParentID = parentID
                                });
                                syncLog2.OnlineSyncStatus = insert2.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                syncLog2.OnlineCommercialID = insert2.Code == 1 ? (insert2.Data?.ID ?? 0).ToString() : "";
                                if (insert2.Code != 1)
                                {
                                    // 已存在
                                    var existCategory = existCategoryList.FirstOrDefault(e => e.Name == syncLog2.CommercialName && e.ParentID == parentID);
                                    if(existCategory!=null)
                                        syncLog2.OnlineSyncStatus = Enum.DataSync.DataSyncStatus.Success;
                                    syncLog2.OnlineCommercialID = (existCategory?.ID ?? 0)+"";
                                }
                                syncLog2.OnlineErrMsg = insert2.Message;
                                
                                syncLogs.Add(syncLog2);
                            }
                            else
                            {
                                var update = await Mc.Mall.Client.APIClient.GetInstance.UpdateMallCategoryAsync(new Mall.Service.ContractModel.UpdateMallCateRequest()
                                {
                                    ID = dataSyncLog2.OnlineCommercialID.ToInt(),
                                    MallID = syncLog2.MallID,
                                    Name = syncLog2.CommercialName
                                });
                                if (update.Code == 1)
                                {
                                    syncLog2.OnlineCommercialID = update.Data.ID.ToString();
                                    dataSyncLog2.OnlineCommercialID = update.Data.ID.ToString();
                                    if(update.Data.ParentID == 0)
                                    {
                                        dataSyncLog2.OnlineSyncStatus = Enum.DataSync.DataSyncStatus.Fail;
                                        dataSyncLog2.OnlineErrMsg = "业态层级不匹配";
                                        await DBCommercialSyncRepository.UpdateSyncLog(dataSyncLog2);
                                        continue;
                                    }
                                }
                                dataSyncLog2.OnlineSyncStatus = update.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                dataSyncLog2.OnlineErrMsg = update.Message;
                                dataSyncLog2.LastSyncTime = DateTime.Now;
                                dataSyncLog2.CommercialName = syncLog2.CommercialName;
                                dataSyncLog2.CommercialCode = syncLog2.CommercialCode;
                                dataSyncLog2.CommercialID = syncLog2.CommercialID;
                                dataSyncLog2.CommercialLevel = syncLog2.CommercialLevel;
                                dataSyncLog2.ParentCommercialCode = commercial.pcode;
                                dataSyncLog2.ParentCommercialName = commercial.pname;
                                dataSyncLog2.ParentOnlineCommercialID = parentID.ToString();
                                await DBCommercialSyncRepository.UpdateSyncLog(dataSyncLog2);
                            }
                            #endregion
                            // 同步创建业态映射关系
                            var commercialTypeShip = new CommercialTypeShip
                            {
                                Crm_First_Code = commercial.pcode,
                                Crm_Second_Code = commercial.code,
                                Crm_Name = commercial.name,
                                IsDefaultCommercialType = false,
                                Mallcoo_First_Code = parentID+"",
                                Mallcoo_First_Name = commercial.pname,
                                Mallcoo_Second_Code = syncLog2.OnlineCommercialID,
                                Mallcoo_Second_Name = commercial.name,
                                UpdateTime = DateTime.Now,
                                Creator = "自动同步",
                                MallID = mallship.MallID
                            };
                            await commercialTypeShipRepository.FindOneAndUpdateAsync(e=>e.MallID == mallship.MallID 
                                && e.Crm_First_Code == commercialTypeShip.Crm_First_Code && e.Crm_Second_Code == commercialTypeShip.Crm_Second_Code, 
                                commercialTypeShip,isUpsert:true);
                            #endregion
                            await DBCommercialSyncRepository.CreateSyncLogS(syncLogs);
                        }
                        catch (Exception ex)
                        {
                            continue;
                        }
                    }
                }

            }).Start();

        }


        public static async Task<bool> deleteShopSyncData(DeleteShopSyncDataRequest request)
        {
            switch (request.type)
            {
                case 0:
                    await shopFloorShipRepository.DeleteManyAsync(x => x.MallID == request.Mallid);
                    break;
                case 1:
                    await mallRelationShipRepository.DeleteManyAsync(x => x.MallID == request.Mallid);
                    break;
                case 2:
                    await commercialTypeShipRepository.DeleteManyAsync(x => x.MallID == request.Mallid);
                    break;
                case 3:
                    await syncRecordRepository.DeleteManyAsync(x => x.MallID == request.Mallid);
                    break;
            }
            return true;
        }


        #region 商户重新同步
        /// <summary>
        /// 重新同步
        /// </summary>
        /// <returns></returns>
        public static void ShopRetrySyncJob()
        {
            new Task(async () =>
            {

                // 获取配置的商场
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel && e.MallScope != Enum.MallScopeName.XTD&&e.MallScope != Enum.MallScopeName.XTD_V2);
                if (mallships.Count == 0)
                {
                    return;
                }
                var config_online_mallids = mallships.Select(e => e.MallID).ToList();
                var reSyncList = await crmShopSyncLogRepository.GetListAsync(Builders<CrmDataSyncLog>.Filter.Where(e => e.SyncStatus == Enum.LD.SyncStatus.Doing
                    && config_online_mallids.Contains(e.MallID) && e.SyncType == Enum.LD.SyncType.Shop), sort: Builders<CrmDataSyncLog>.Sort.Descending(e => e.SyncTime), limit: 200);
                if (reSyncList.Count == 0)
                {
                    return;
                }
                foreach (var syncData in reSyncList)
                {
                    #region 商户数据
                    if (syncData.SyncType == Enum.LD.SyncType.Shop)
                    {
                        var item_index = config_online_mallids.IndexOf(syncData.MallID);
                        var shop = syncData.CrmShop;
                        // 查询商户是否存在（修改成根据商户主数据编号查询）
                        var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                        {
                            MallID = syncData.MallID,
                            MainID = shop.OldStoreCode,
                            IsIgoredStatus=true,
                        });
                        var private_sid = "";
                        if (shopRes.Code == 1 && shopRes.Data != null)
                        {
                            private_sid = shopRes.Data.ShopCode;
                            if (string.IsNullOrEmpty(private_sid))
                            {
                                syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}私有crm同步失败,原因:MP未维护商户外部编号";
                                syncData.SyncResult = false;
                                syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                                await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                                continue;
                            }
                        }
                        #region 私有crm数据同步
                        var parvate_mid = syncData.PrivateMid;
                        if (parvate_mid > 0)
                        {
                            var update_private_shop = new
                            {
                                ShopID = private_sid,
                                MallID = parvate_mid,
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

                            #region 商户街区匹配
                            int? blockID = null;
                            var mallship = mallships.FirstOrDefault(e => e.MallID == syncData.MallID);
                            if (mallship.BlockRelationShips != null && !string.IsNullOrEmpty(syncData.CrmShop.mallCode))
                            {
                                var block = mallship.BlockRelationShips.FirstOrDefault(e => e.CrmBlockID == syncData.CrmShop.mallCode);
                                if (block != null)
                                {
                                    blockID = int.Parse(block.MallBlockID);
                                }
                            }
                            #endregion



                            #region 线上CRM数据同步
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
                                    MallID = syncData.MallID,
                                    Name = syncData.CrmShop.name,
                                    ShopFloorList = (shopFloors.Count > 0 ? shopFloors.Select(e => new Mall.Service.ContractModel.ShopFloor
                                    {
                                        DoorNo = e.DoorNo,
                                        FloorID = Convert.ToInt32(e.FloorID),
                                        FloorName = e.FloorName
                                    }).ToList() : null),
                                    SubCommercialTypeID = int.Parse(comm_ship.Mallcoo_Second_Code),
                                    ShopMode = Mall.Enum.ShopMode.RealityShop,
                                    ShopType = Mall.Enum.ShopType.Noraml,
                                    Status = (Mc.Mall.Enum.Status)(int.Parse(syncData.CrmShop.active)),
                                    ShopCode = parvate_mid == 0 ? syncData.CrmShop.storeCode : private_sid,
                                    ShopID = shopRes.Data.ShopID,
                                    MainID = syncData.CrmShop.storeCode,
                                    BlockID = blockID
                                    //PinYin = shoppNamePinyin
                                });

                                if (updateshop_res.Code == 1)
                                {
                                    isOk = true;
                                    // 更新成功
                                    syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}同步成功";
                                    syncData.SyncResult = true;
                                    syncData.SyncStatus = Enum.LD.SyncStatus.Success;
                                    await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                                }
                                else
                                {
                                    isOk = false;
                                    errorLog = updateshop_res.Message;
                                }
                            }
                            else
                            {
                                // 不存在，新增
                                var addshop_res = await Mc.Mall.Client.APIClient.GetInstance.AddShopField(new Mall.Service.ContractModel.AddShopFieldRequest
                                {
                                    CommercialTypeID = int.Parse(comm_ship.Mallcoo_First_Code),
                                    MallID = syncData.MallID,
                                    Name = syncData.CrmShop.name,
                                    ShopFloorList = (shopFloors.Count > 0 ? shopFloors.Select(e => new Mall.Service.ContractModel.ShopFloor
                                    {
                                        DoorNo = e.DoorNo,
                                        FloorID = Convert.ToInt32(e.FloorID),
                                        FloorName = e.FloorName
                                    }).ToList() : null),
                                    SubCommercialTypeID = int.Parse(comm_ship.Mallcoo_Second_Code),
                                    ShopMode = Mall.Enum.ShopMode.RealityShop,
                                    ShopType = Mall.Enum.ShopType.Noraml,
                                    Status = (Mc.Mall.Enum.Status)(int.Parse(syncData.CrmShop.active)),
                                    ShopCode = parvate_mid == 0 ? syncData.CrmShop.storeCode : private_sid,
                                    MainID = syncData.CrmShop.storeCode,
                                    BlockID = blockID
                                    //PinYin = shoppNamePinyin
                                });
                                if (addshop_res.Code == 1)
                                {
                                    isOk = true;
                                    // 更新成功
                                    syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}同步成功";
                                    syncData.SyncResult = true;
                                    syncData.SyncStatus = Enum.LD.SyncStatus.Success;
                                    await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                                }
                                else
                                {
                                    isOk = false;
                                    errorLog = addshop_res.Message;
                                }
                            }
                            #endregion
                        }
                        catch (Exception ex)
                        {
                            isOk = false;
                            errorLog = "线上商户新增异常" + ex.Message;

                        }
                        #endregion

                        if (!isOk)
                        {
                            // 更新失败
                            syncData.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}同步失败，{errorLog}";
                            syncData.SyncResult = false;
                            syncData.SyncStatus = Enum.LD.SyncStatus.Fail;
                            await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == syncData.ID, syncData);
                        }
                    }
                    #endregion
                }
            }).Start();
        }
        #endregion

        #region 初始化同步
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> initShopSync(InitShopSyncRequest request)
        {
            var mallship = await mallRelationShipRepository.GetAsync(e => !e.IsDel && e.MallID == request.Mallid);
            if (mallship == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "未获取到配置"
                };
            }
            if (string.IsNullOrEmpty(mallship.CrmMallID))
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "未配置商场对应的crmmallid"
                };
            }
            new Task(async () =>
            {
                var endTime = request.StartTime;
                do
                {
                    var startTime = endTime;
                    endTime = startTime.AddMonths(1);
                    if (endTime > request.EndTime)
                    {
                        endTime = request.EndTime;
                    }
                    try
                    {
                        #region 商户信息同步
                        var shoplist_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                        {
                            MallID = mallship.MallID,//mallship.MallID,
                            Method = "ShopDataList",
                            Args = new List<string> { startTime.ToString("yyyy-MM-dd HH:mm:ss"), mallship.CrmMallID, endTime.ToString("yyyy-MM-dd HH:mm:ss") }
                        });
                        if (shoplist_res.Code == 1 && !string.IsNullOrEmpty(shoplist_res.Data))
                        {
                            var shopList = shoplist_res.Data.ToJsonObject<List<CrmShopModel>>();
                            if (shopList != null)
                            {
                                foreach (var crmShop in shopList)
                                {
                                    if (crmShop.mallId != mallship.CrmMallID)
                                    {
                                        continue;
                                    }
                                    // 中洲湾定制
                                    if (mallship.MallID == 12221
                                        && (string.IsNullOrEmpty(crmShop.propertyNature) || crmShop.propertyNature != "商铺(1)"))
                                    {
                                        continue;
                                    }

                                    // 一级业态存在 二级业态不存在 取默认值
                                    if (string.IsNullOrEmpty(crmShop.operationType2) && !string.IsNullOrEmpty(crmShop.operationType1))
                                    {
                                        var default_comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                            && e.Crm_First_Code == crmShop.operationType1);
                                        if (default_comm_ship != null)
                                            crmShop.operationType2 = default_comm_ship.Crm_Second_Code;
                                    }

                                    #region 一级业态或者二级业态不存在的数据不同步
                                    if (string.IsNullOrEmpty(crmShop.operationType2) || string.IsNullOrEmpty(crmShop.operationType1))
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShopCode = crmShop.storeCode,
                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                            MallID = mallship.MallID,
                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                            Name = crmShop.name,
                                            SyncResult = false,
                                            IsHaveFloor = true,
                                            IsHaveCommercialType = true,
                                            ErrLog = $"商户业态不存在",
                                            SyncTime = DateTime.Now,
                                        });
                                        if (!mallship.HasDeafultComm)
                                            continue;
                                    }
                                    #endregion

                                    if (string.IsNullOrEmpty(crmShop.OldStoreCode))
                                    {
                                        crmShop.OldStoreCode = crmShop.storeCode;
                                    }

                                    // 查询商户是否存在（修改成根据商户主数据编号查询）
                                    var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                                    {
                                        MallID = mallship.MallID,
                                        MainID = crmShop.OldStoreCode,
                                        IsIgoredStatus=true,
                                    });

                                    var private_sid = "";
                                    if (shopRes.Code == 1 && shopRes.Data != null)
                                    {
                                        private_sid = shopRes.Data.ShopCode;
                                        if (string.IsNullOrEmpty(private_sid))
                                        {
                                            await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                            {
                                                CrmShop = crmShop,
                                                CrmShopCode = crmShop.storeCode,
                                                SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                MallID = mallship.MallID,
                                                PrivateMid = mallship.OfflineMallID,
                                                IsHaveFloor = crmShop.IsHaveFloor,
                                                IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                                SyncStatus = Enum.LD.SyncStatus.Fail,
                                                Name = crmShop.name,
                                                SyncResult = false,
                                                ErrLog = $"私有crm同步失败,原因:MP未维护商户外部编号",
                                                SyncTime = DateTime.Now,
                                            });
                                            continue;
                                        }
                                    }
                                    #region 私有crm数据同步
                                    var private_mid = mallship.OfflineMallID;
                                    if (private_mid != 0)
                                    {
                                        var update_private_shop = new
                                        {
                                            ShopID = private_sid,
                                            MallID = private_mid,
                                            Name = crmShop.name,
                                            ShopType = 1,
                                            ThirdShopID = crmShop.storeCode,
                                            Status = crmShop.active,
                                            ThirdMallCategoryID = crmShop.operationType2.DefaultVal(mallship.ThirdMallCategoryID),
                                        };
                                        var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                        {
                                            MallID = mallship.MallID,//mallship.MallID,
                                            Method = "ShopAddModify",
                                            Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                                        });
                                        if (update_private_shop_res.Code != 1)
                                        {
                                            await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                            {
                                                CrmShop = crmShop,
                                                CrmShopCode = crmShop.storeCode,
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
                                                CrmShopCode = crmShop.storeCode,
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
                                        if (!mallship.HasDeafultComm)
                                        {
                                            await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                            {
                                                CrmShop = crmShop,
                                                CrmShopCode = crmShop.storeCode,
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

                                        comm_ship = new CommercialTypeShip
                                        {
                                            Mallcoo_First_Code = mallship.CommercialTypeID.HasValue ? mallship.CommercialTypeID.Value.ToString() : "0",
                                            Mallcoo_Second_Code = mallship.SubCommercialTypeID.HasValue ? mallship.SubCommercialTypeID.Value.ToString() : "0"
                                        };
                                    }

                                    // 楼层处理
                                    var shopFloors = new List<ShopFloor>();
                                    if (!string.IsNullOrEmpty(crmShop.floor))
                                    {
                                        crmShop.Floors = new List<Floor> {
                                        new Floor {
                                            FloorName = crmShop.floor,
                                            DoorNo = crmShop.locCodeList ?? crmShop.address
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
                                            foreach (var floorShip in floorShips)
                                            {
                                                if (!shopFloors.Any(e => e.FloorID == floorShip.Mallcoo_Floor_ID))
                                                {
                                                    shopFloors.Add(new ShopFloor
                                                    {
                                                        FloorID = floorShip.Mallcoo_Floor_ID,
                                                        FloorName = floorShip.Mallcoo_Floor_Name,
                                                        DoorNo = crmShop.Floors.FirstOrDefault(f => f.FloorName == floorShip.Crm_Floor_Name)?.DoorNo ?? ""
                                                    });
                                                }
                                            }
                                        }
                                    }
                                    #endregion

                                    #region 商户街区匹配
                                    int? blockID = null;
                                    if (mallship.BlockRelationShips != null && !string.IsNullOrEmpty(crmShop.mallCode))
                                    {
                                        var block = mallship.BlockRelationShips.FirstOrDefault(e => e.CrmBlockID == crmShop.mallCode);
                                        if (block != null)
                                        {
                                            blockID = int.Parse(block.MallBlockID);
                                        }
                                    }
                                    #endregion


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
                                            ShopCode = private_mid == 0 ? crmShop.storeCode : private_sid,
                                            ShopID = shopRes.Data.ShopID,
                                            MainID = crmShop.storeCode,
                                            BlockID = blockID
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
                                        Mc.Mall.Enum.Status shopStatus = (Mc.Mall.Enum.Status)(int.Parse(crmShop.active));
                                        if (mallship.MallID == 12888)
                                        {
                                            shopStatus = Mc.Mall.Enum.Status.Freezed;
                                        }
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
                                            Address = crmShop.address,
                                            ShopType = Mall.Enum.ShopType.Noraml,
                                            Status = shopStatus,//(Mc.Mall.Enum.Status)(int.Parse(crmShop.active)),
                                            ShopCode = private_mid == 0 ? crmShop.storeCode : private_sid,
                                            BlockID = blockID,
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
                        }
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        Mc.Util.LocalLog.GetInstance.LogError("商户信息同步异常" + ex.Message, ex);
                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                        {
                            MallID = mallship.MallID,
                            SyncResult = false,
                            ErrLog = $"商户信息同步异常：{ex.Message}",
                            SyncTime = DateTime.Now,
                            SyncStatus = Enum.LD.SyncStatus.Fail,
                        });
                    }
                } while (endTime < request.EndTime);
            }).Start();
            return new ContractModel.ResponseModel();
        }

        public static async Task<ResponseModel<string>> DelDBCommercialSync(BaseMallIdRequest request)
        {
            await DBCommercialSyncRepository.DeleteManyAsync(e => e.MallID == request.Mallid);
            return new ResponseModel<string>();
        }

        /// <summary>
        /// 重置商户同步时间
        /// </summary>
        /// <param name="request"></param>
        /// <exception cref="NotImplementedException"></exception>
        public static async Task ResetShopDataSyncTime(InitShopSyncRequest request)
        {
            var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.Shop && e.MallID == request.Mallid);
            if (lastRecord != null)
            {
                lastRecord.LastSyncTime = request.StartTime;
                // 更新同步起始时间
                await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == lastRecord.MallID && e.Module == Enum.LD.SyncModule.Shop,
                                lastRecord);
            }
        }
        #endregion
    }
}
