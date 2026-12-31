using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Service.ServiceModel;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.Entity.BusinessModel;
using Mc.Custom.Entity.LD;
using Mc.Custom.Entity.OpenPlatform_Ext;
using Mc.MVip.Contract.Model;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service
{
    public class XMSMService : BaseBusiness
    {
        private MLong_CustomRepostory<SyncRecord> syncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SyncRecord>>();
        private MLong_CustomRepostory<ShopFloorShip> shopFloorShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopFloorShip>>();
        private MLong_CustomRepostory<CrmDataSyncLog> MerchantSynchLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CrmDataSyncLog>>();
        private MLong_CustomRepostory<CommercialTypeShip> commercialTypeShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CommercialTypeShip>>();
        private static MLong_CustomRepostory<CrmDataSyncLog> crmShopSyncLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CrmDataSyncLog>>();
        private ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();

        /// <summary>
        /// 
        /// </summary>
        public async Task MerchantSynchJob()
        {
            await doService(Task.Run(async () =>
              {
                  Mc.Util.LocalLog.GetInstance.LogInfo($"商户信息同步-{DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                  // 此处的配置是 线上crm#私有crm#线下crm#是否同步商铺数据,线上crm#私有crm#线下crm#是否同步商铺数据,线上crm#私有crm#线下crm#是否同步商铺数据（不等于1为商户同步周期）
                  var config_mallid_res = await MallExtentionConfigService.GetMallExtentionConfigByKey(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                  {
                      ConfigKey = "MerchantSynch",
                      MallID = 10000
                  });
                  List<MerchantSynchModel> config = null;
                  if (config_mallid_res.Code == 1 && config_mallid_res.Data != null)
                  {
                      config = JsonConvert.DeserializeObject<List<MerchantSynchModel>>(config_mallid_res.Data.ConfigValue);
                  }
                  if (config != null)
                  {
                      Parallel.ForEach(config, async (item) =>
                      {
                          //该商场楼层信息
                          var floorShips = await shopFloorShipRepository.GetListAsync(e => e.MallID == item.mallid);
                          var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.Shop && e.MallID == item.mallid);
                          if (lastRecord == null)
                          {
                              lastRecord = new SyncRecord()
                              {
                                  LastSyncTime = item.Begin,
                                  MallID = item.mallid,
                                  Module = Enum.LD.SyncModule.Shop,
                                  EndTime = item.End
                              };
                          }
                          else
                          {
                              if (lastRecord.LastSyncTime.AddMonths(1) < DateTime.Now)
                              {
                                  lastRecord.EndTime = lastRecord.LastSyncTime.AddMonths(1);
                              }
                              else
                              {
                                  lastRecord.EndTime = DateTime.Now;
                              }
                          }
                          item.Begin = lastRecord.LastSyncTime;
                          item.End = lastRecord.EndTime;
                          List<OpenCommercial> openCommercials = null;
                          List<CommercialTypeShip> commercialTypeShips = null;
                          if (item.FormatType == 2)
                          {
                              commercialTypeShips = await commercialTypeShipRepository.GetListAsync(e => e.MallID == item.mallid);
                          }
                          else if (item.FormatType == 1)
                          {
                              //该商场的业态
                              var CommercialListResponse = MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                              {
                                  MallID = item.mallid,
                                  Method = "CommercialList",
                                  Args = new List<string> { "{ \"Level\":1,  \"ParentID\":null,\"PageIndex\":1,  \"PageSize\":2000}" }
                              });
                              if (CommercialListResponse.Code == 1 && CommercialListResponse.Data != null)
                              {
                                  openCommercials = CommercialListResponse.Data.GetJsonString("Data").ToJsonObject<List<OpenCommercial>>();
                              }
                          }
                          ApiResult<string> shoplist_res = null;
                          var arryPno = item.Pno.Split('、');
                          if (arryPno.Length > 0)
                          {
                              foreach (var pno in arryPno)
                              {
                                  item.Pno = pno;

                                  #region 请求开放平台保存商户数据
                                  shoplist_res = MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                  {
                                      MallID = item.mallid,
                                      Method = "GetStoreInfo",
                                      Args = new List<string> { JsonConvert.SerializeObject(item) }
                                  });
                                  if (shoplist_res.Code != 1)
                                  {
                                      return;
                                  }
                                  var shopList = shoplist_res.Data.GetJsonString("storeList").ToJsonObject<List<CrmShopModel>>();
                                  foreach (var shop in shopList)
                                  {
                                      #region 线上CRM数据同步
                                      //业态
                                      CommercialTypeShip comm_ship = null;
                                      if (shop.IsHaveCommercialType)
                                      {
                                          if (item.FormatType == 1 && openCommercials != null)
                                          {
                                              if (!string.IsNullOrEmpty(shop.operationType1) && string.IsNullOrEmpty(shop.operationType2))
                                              {
                                                  shop.operationType2 = openCommercials.Where(x => x.ParentName == shop.operationType1).FirstOrDefault()?.ParentName;
                                              }
                                              #region 二级业态不存在的数据不同步
                                              if (string.IsNullOrEmpty(shop.operationType2))
                                              {
                                                  await MerchantSynchLogRepostory.InsertAsync(new CrmDataSyncLog
                                                  {
                                                      CrmShop = shop,
                                                      CrmShopCode = shop.storeCode,
                                                      SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                      MallID = item.mallid,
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

                                              OpenCommercial commercial = openCommercials.Where(x => x.Name == shop.operationType2).OrderByDescending(x => x.ParentID).FirstOrDefault();
                                              if (commercial == null)
                                              {
                                                  await MerchantSynchLogRepostory.InsertAsync(new CrmDataSyncLog
                                                  {
                                                      CrmShop = shop,
                                                      CrmShopCode = shop.storeCode,
                                                      MallID = item.mallid,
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
                                              comm_ship = new CommercialTypeShip()
                                              {
                                                  Mallcoo_First_Code = commercial?.ParentID + "",
                                                  Mallcoo_Second_Code = commercial?.ID + ""
                                              };
                                          }
                                          else if (item.FormatType == 2 && commercialTypeShips != null)
                                          {
                                              // 一级业态存在 二级业态不存在 取默认值
                                              if (string.IsNullOrEmpty(shop.operationType2) && !string.IsNullOrEmpty(shop.operationType1))
                                              {
                                                  var default_comm_ship = commercialTypeShips.Where(x => x.Crm_First_Code == shop.operationType1).FirstOrDefault();
                                                  if (default_comm_ship != null)
                                                  {
                                                      shop.operationType2 = default_comm_ship.Crm_Second_Code;
                                                  }
                                                  #region 一级业态或者二级业态不存在的数据不同步
                                                  if (string.IsNullOrEmpty(shop.operationType2) || string.IsNullOrEmpty(shop.operationType1))
                                                  {
                                                      await MerchantSynchLogRepostory.InsertAsync(new CrmDataSyncLog
                                                      {
                                                          CrmShop = shop,
                                                          CrmShopCode = shop.storeCode,
                                                          SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                          MallID = item.mallid,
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
                                              comm_ship = commercialTypeShips.FirstOrDefault(x => x.Crm_Second_Code == shop.operationType2);
                                              // 业态信息
                                              if (comm_ship == null)
                                              {
                                                  await MerchantSynchLogRepostory.InsertAsync(new CrmDataSyncLog
                                                  {
                                                      CrmShop = shop,
                                                      CrmShopCode = shop.storeCode,
                                                      MallID = item.mallid,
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
                                      }
                                      // 楼层处理
                                      var floorid = floorShips.FirstOrDefault(x => x.Crm_Floor_Name == shop.floor)?.Mallcoo_Floor_ID;
                                      var shopFloors = new List<ShopFloor>() { new ShopFloor() { DoorNo = shop.storeCode, FloorName = shop.floor, FloorID = (string.IsNullOrEmpty(floorid) ? "0" : floorid) + "" } };

                                      var entity = new OpenShopModel
                                      {
                                          DevShopID = shop.storeid,
                                          CrmShopID = shop.storeid,
                                          Name = HttpUtility.UrlEncode(shop.name),
                                          CommercialTypeID = comm_ship?.Mallcoo_First_Code,
                                          SubCommercialTypeID = comm_ship?.Mallcoo_Second_Code,
                                          ShopType = "1",
                                          Status = (shop.active == "1" ? 1 : 0) + "",
                                          ShopFloorList = (shopFloors.Count > 0 ? shopFloors : null),
                                          Area = Convert.ToDouble(shop.storeArea)
                                      };
                                      if (item.BlockConfig != null && item.BlockConfig.ContainsKey(item.Pno))
                                      {
                                          entity.BlockID = item.BlockConfig[item.Pno].ToString();
                                      }
                                      //更新商户信息
                                      var updateshop_res = ExecMethod(entity, item.mallid, "UpdateShop");
                                      var errorLog = updateshop_res.Message;
                                      var isOk = false;
                                      CrmDataSyncLog dataSyncLog = new CrmDataSyncLog()
                                      {
                                          CrmShop = shop,
                                          MallID = item.mallid,
                                          SyncStatus = Enum.LD.SyncStatus.Fail,
                                          ErrLog = errorLog,
                                          SyncTime = DateTime.Now,
                                          CrmShopCode = shop.storeCode,
                                          SyncDest = Enum.LD.SyncDest.OnlineCRM,
                                          Name = shop.name,
                                          SyncResult = false,
                                          IsHaveFloor = shop.IsHaveFloor,
                                          IsHaveCommercialType = shop.IsHaveCommercialType
                                      };
                                      if (updateshop_res.Code == 1)
                                      {
                                          var updateshopObj = updateshop_res.Data.ToJsonObject<OPAPIResponse<UpdateShopResponseModel>>();
                                          errorLog = updateshopObj.Message;
                                          if (updateshopObj.Code == 1)
                                          {
                                              LogOK(dataSyncLog);
                                              isOk = true;
                                          }
                                          else if (updateshopObj.Code == 20)
                                          {
                                              var addshop_res = ExecMethod(entity, item.mallid, "CreateShop");
                                              var addshopObj = addshop_res.Data.ToJsonObject<OPAPIResponse<UpdateShopResponseModel>>();
                                              if (addshopObj.Code == 1)
                                              {
                                                  LogOK(dataSyncLog);
                                                  isOk = true;
                                              }
                                              errorLog = addshopObj.Message;
                                          }
                                      }
                                      #endregion
                                      if (!isOk)
                                      {
                                          dataSyncLog.ErrLog = errorLog;
                                          dataSyncLog.SyncStatus = Enum.LD.SyncStatus.Fail;
                                          await MerchantSynchLogRepostory.InsertAsync(dataSyncLog);
                                      }
                                  }
                                  #endregion
                              }
                          }
                          if (shoplist_res != null)
                          {
                              //更新最后一次获取时间
                              lastRecord.LastSyncTime = Convert.ToDateTime(shoplist_res.Data.GetJsonString("timenow"));
                              await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == item.mallid && e.Module == Enum.LD.SyncModule.Shop, lastRecord, true);
                          }
                      });
                  }
              }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task MerchantSynchNewJob()
        {
            await doService(Task.Run(async () =>
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"厦门SM商户信息同步-{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfigByKey(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    ConfigKey = "XMSMShopSynchExtConfig",
                    MallID = 10008
                });

                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    var shopSynchExtConfig = mallExtentionConfig.Data.ConfigValue.ToJsonObject<XMSMShopSynchExtConfig>();
                    if (shopSynchExtConfig != null)
                    {
                        //是否开启服务
                        if (!shopSynchExtConfig.isOpen)
                        {
                            return;
                        }
                        SyncRecord lastRecord = new SyncRecord();
                        var getTime = DateTime.Parse(shopSynchExtConfig.beginTime);

                        foreach (var item in shopSynchExtConfig.mallExtConfig)
                        {
                            //获取最后一次同步记录
                            lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.Shop && e.MallID == item.mallID);
                            if (lastRecord != null)
                            {
                                //最后一次同步时间加一个月
                                var lastSyncTime = lastRecord.LastSyncTime.AddMonths(1);
                                if (lastSyncTime > DateTime.Now)
                                {
                                    //大于当前时间取当前时间
                                    lastSyncTime = DateTime.Now;
                                }
                                getTime = lastSyncTime;
                            }

                            foreach (var block in shopSynchExtConfig.mallCode)
                            {
                                var synchModel = new MerchantSynchModel()
                                {
                                    Begin = getTime,
                                    Pno = block.mallCode
                                };
                                var result = await invokeMethod(item.mallID, "getSMStoreInfo", synchModel);
                                if (result.Code != 1)
                                {
                                    return;
                                }
                                else
                                {
                                    //商户列表
                                    var shopList = result.Data.GetJsonString("storeList").ToJsonObject<List<CrmShopModel>>();
                                    if (shopList != null)
                                    {
                                        foreach (var shop in shopList)
                                        {
                                            try
                                            {

                                                #region 业态
                                                //if (shop.operationType2 == "Department Store")
                                                //{

                                                //}
                                                if (shop.IsHaveCommercialType)
                                                {
                                                    // 二级业态存在
                                                    if (!string.IsNullOrEmpty(shop.operationType2))
                                                    {
                                                        var default_comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == item.mallID && e.Crm_Second_Code == shop.operationType2);
                                                        if (default_comm_ship != null)
                                                        {
                                                            shop.operationType2 = default_comm_ship.Crm_Second_Code;
                                                        }
                                                    }
                                                    // 二级业态不存在的数据不同步
                                                    if (string.IsNullOrEmpty(shop.operationType2))
                                                    {
                                                        await AddCrmDataSyncLog(new CrmDataSyncLog
                                                        {
                                                            CrmShop = shop,
                                                            CrmShopCode = shop.storeCode,
                                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                            MallID = item.mallID,
                                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                                            Name = shop.name,
                                                            SyncResult = false,
                                                            IsHaveFloor = shop.IsHaveFloor,
                                                            IsHaveCommercialType = shop.IsHaveCommercialType,
                                                            ErrLog = $"厦门SM-商户业态不存在,一级业态:{shop.operationType1}，二级业态:{shop.operationType2}",
                                                            SyncTime = DateTime.Now,
                                                        });
                                                        continue;
                                                    }

                                                }

                                                #endregion

                                                #region 商户

                                                var isSuccess = false;
                                                #region 私有crm商户添加或修改

                                                var updatecrmshop = new
                                                {
                                                    MallID = item.crmMallID,
                                                    Name = HttpUtility.UrlDecode(shop.name),
                                                    ShopType = 1,
                                                    ThirdShopID = shop.storeCode,
                                                    Status = shop.active == "1" ? 1 : 0,
                                                    ThirdMallCategoryID = shop.operationType2,
                                                    Address = shop.address
                                                };
                                                //同步私有crm
                                                var crmShopResult = await invokeMethod(item.mallID, "ShopAddModify", updatecrmshop);
                                                if (crmShopResult.Code != 1)
                                                {
                                                    await AddCrmDataSyncLog(new CrmDataSyncLog
                                                    {
                                                        CrmShop = shop,
                                                        CrmShopCode = shop.storeCode,
                                                        SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                        MallID = item.mallID,
                                                        IsHaveFloor = shop.IsHaveFloor,
                                                        IsHaveCommercialType = shop.IsHaveCommercialType,
                                                        SyncStatus = Enum.LD.SyncStatus.Fail,
                                                        Name = shop.name,
                                                        SyncResult = false,
                                                        ErrLog = $"私有crm:{item.crmMallID}同步失败,原因:{crmShopResult.Message}",
                                                        SyncTime = DateTime.Now,
                                                    });
                                                    continue;
                                                }
                                                else
                                                {
                                                    await AddCrmDataSyncLog(new CrmDataSyncLog
                                                    {
                                                        CrmShop = shop,
                                                        CrmShopCode = shop.storeCode,
                                                        SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                        MallID = item.mallID,
                                                        IsHaveFloor = shop.IsHaveFloor,
                                                        IsHaveCommercialType = shop.IsHaveCommercialType,
                                                        SyncStatus = Enum.LD.SyncStatus.Success,
                                                        Name = shop.name,
                                                        SyncResult = true,
                                                        ErrLog = $"{crmShopResult.Message}",
                                                        SyncTime = DateTime.Now,
                                                    });
                                                }

                                                #endregion

                                                //私有crm商户ID
                                                var crmShopID = crmShopResult.Data;

                                                #region 业态楼层

                                                CommercialTypeShip comm_ship = null;
                                                if (shop.IsHaveCommercialType)
                                                {
                                                    comm_ship = await commercialTypeShipRepository.GetAsync(e => e.MallID == item.mallID && e.Crm_Second_Code == shop.operationType2);
                                                    // 业态信息
                                                    if (comm_ship == null)
                                                    {
                                                        await AddCrmDataSyncLog(new CrmDataSyncLog
                                                        {
                                                            CrmShop = shop,
                                                            CrmShopCode = shop.storeCode,
                                                            MallID = item.mallID,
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
                                                     new Floor(){
                                                         FloorName = shop.floor,
                                                         DoorNo = shop.address
                                                     }
                                                 };
                                                }
                                                string blockID = null;
                                                var blockIDs = new List<string>();
                                                shop.IsHaveFloor = false;
                                                if (shop.IsHaveFloor)
                                                {
                                                    #region 商户楼层信息
                                                    if (shop.Floors != null && shop.Floors.Count > 0)
                                                    {
                                                        var floors = shop.Floors.Select(e => e.FloorName).ToList();
                                                        var floorShips = await shopFloorShipRepository.GetListAsync(e => e.MallID == item.mallID && floors.Contains(e.Crm_Floor_Name));
                                                        if (floorShips != null)
                                                        {
                                                            shopFloors = floorShips.Select(e => new ShopFloor
                                                            {
                                                                FloorID = e.Mallcoo_Floor_ID,
                                                                FloorName = e.Mallcoo_Floor_Name,
                                                                DoorNo = shop.Floors.FirstOrDefault(f => f.FloorName == e.Crm_Floor_Name)?.DoorNo ?? ""
                                                            }).ToList();
                                                            blockIDs = floorShips.Where(e => !string.IsNullOrEmpty(e.Mallcoo_Block_ID)).Select(e => e.Mallcoo_Block_ID).ToList();
                                                        }
                                                    }
                                                    #endregion
                                                }
                                                if (blockIDs != null && blockIDs.Count() > 0)
                                                {
                                                    if (blockIDs.Count == 1)
                                                    {
                                                        blockID = blockIDs.FirstOrDefault();
                                                    }
                                                    else
                                                    {
                                                        blockID = blockIDs.FirstOrDefault(e => e.Contains(block.mallCode));
                                                    }
                                                    if (!string.IsNullOrEmpty(blockID))
                                                    {
                                                        var bids = blockID.Split('_');
                                                        blockID = bids[0];
                                                    }
                                                }

                                                #endregion

                                                #region 添加或修改mp后台商户信息
                                                long mpShopId = 0;
                                                // 查询mp商户信息
                                                var getShopInfo = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                                                {
                                                    MallID = item.mallID,
                                                    ShopCode = crmShopID
                                                });
                                                List<Mc.Mall.Service.ContractModel.ShopFloor> mpFloors = new List<Mc.Mall.Service.ContractModel.ShopFloor>();
                                                if (shopFloors != null)
                                                {
                                                    mpFloors = shopFloors.Select(s => new Mc.Mall.Service.ContractModel.ShopFloor()
                                                    {
                                                        FloorID = s.FloorID.ToInt32() ?? 0,
                                                        FloorName = s.FloorName,
                                                        DoorNo = s.DoorNo
                                                    }).ToList();
                                                }
                                                var errorLog = "";
                                                if (getShopInfo.Code != 1 || getShopInfo.Data == null)
                                                {
                                                    // 添加商户信息
                                                    var addShopField = await Mc.Mall.Client.APIClient.GetInstance.AddShopField(new Mall.Service.ContractModel.AddShopFieldRequest()
                                                    {
                                                        MallID = item.mallID,
                                                        Name = HttpUtility.UrlDecode(shop.name),
                                                        Area = double.Parse(shop.storeArea),
                                                        ShopCode = crmShopID,
                                                        Updator = "厦门SM数据同步服务",
                                                        Address = shop.address,
                                                        ShopType = Mall.Enum.ShopType.Noraml,
                                                        Status = shop.active == "1" ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed,
                                                        CommercialTypeID = comm_ship?.Mallcoo_First_Code.ToInt32(),
                                                        SubCommercialTypeID = comm_ship?.Mallcoo_Second_Code.ToInt32(),
                                                        ShopFloorList = mpFloors,
                                                        BlockID = blockID.ToInt32() ?? block.blockID.ToInt32()
                                                    });
                                                    if (addShopField.Code == 1)
                                                    {
                                                        mpShopId = addShopField.Data.ShopID;
                                                    }
                                                    else
                                                    {
                                                        await AddCrmDataSyncLog(new CrmDataSyncLog
                                                        {
                                                            CrmShop = shop,
                                                            CrmShopCode = shop.storeCode,
                                                            SyncDest = Enum.LD.SyncDest.OnlineCRM,
                                                            MallID = item.mallID,
                                                            IsHaveFloor = shop.IsHaveFloor,
                                                            IsHaveCommercialType = shop.IsHaveCommercialType,
                                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                                            Name = shop.name,
                                                            SyncResult = false,
                                                            ErrLog = $"mp后台商户添加失败,原因:{addShopField.Message}",
                                                            SyncTime = DateTime.Now,
                                                        });
                                                        continue;
                                                    }
                                                }
                                                else
                                                {
                                                    // 修改商户信息
                                                    mpShopId = getShopInfo.Data.ShopID;
                                                    var updateShop = await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(new Mall.Service.ContractModel.UpdateShopFieldRequest()
                                                    {
                                                        MallID = item.mallID,
                                                        ShopID = mpShopId,
                                                        Name = HttpUtility.UrlDecode(shop.name),
                                                        Area = double.Parse(shop.storeArea),
                                                        ShopCode = crmShopID,
                                                        Address = shop.address,
                                                        ShopType = Mall.Enum.ShopType.Noraml,
                                                        Status = shop.active == "1" ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed,
                                                        CommercialTypeID = comm_ship?.Mallcoo_First_Code.ToInt32(),
                                                        SubCommercialTypeID = comm_ship?.Mallcoo_Second_Code.ToInt32(),
                                                        ShopFloorList = mpFloors,
                                                        BlockID = blockID.ToInt32() ?? block.blockID.ToInt32(),
                                                        Updator = "厦门SM数据同步服务",

                                                    });
                                                    if (updateShop.Code != 1)
                                                    {
                                                        await AddCrmDataSyncLog(new CrmDataSyncLog
                                                        {
                                                            CrmShop = shop,
                                                            CrmShopCode = shop.storeCode,
                                                            SyncDest = Enum.LD.SyncDest.OnlineCRM,
                                                            MallID = item.mallID,
                                                            IsHaveFloor = shop.IsHaveFloor,
                                                            IsHaveCommercialType = shop.IsHaveCommercialType,
                                                            SyncStatus = Enum.LD.SyncStatus.Fail,
                                                            Name = shop.name,
                                                            SyncResult = false,
                                                            ErrLog = $"mp后台商户更新失败,原因:{updateShop.Message}",
                                                            SyncTime = DateTime.Now,
                                                        });
                                                    }
                                                }
                                                //商户外部ID
                                                if (mpShopId != 0)
                                                {
                                                    var devShopInfo = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetShopInfoAsync(new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetShopInfoParam()
                                                    {
                                                        MallID = item.mallID,
                                                        DevID = shopSynchExtConfig.devID,
                                                        DevShopID = shop.storeid
                                                    });
                                                    if (devShopInfo.Code != 1)
                                                    {
                                                        var addShop = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.AddThirdPartyShopCodeAsync(new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.AddThirdPartyShopCodeParam()
                                                        {
                                                            MallID = item.mallID,
                                                            ShopID = mpShopId,
                                                            ThirdPartyType = "1",
                                                            ThirdPartyCode = shop.storeid,
                                                            ThirdPartyID = shopSynchExtConfig.devID.ToString()
                                                        });
                                                        if (addShop.Code == 1)
                                                        {
                                                            isSuccess = true;
                                                        }
                                                        else
                                                        {
                                                            await AddCrmDataSyncLog(new CrmDataSyncLog
                                                            {
                                                                CrmShop = shop,
                                                                CrmShopCode = shop.storeCode,
                                                                McShopID = mpShopId,
                                                                MallID = item.mallID,
                                                                Name = shop.name,
                                                                IsHaveFloor = shop.IsHaveFloor,
                                                                IsHaveCommercialType = shop.IsHaveCommercialType,
                                                                SyncResult = true,
                                                                ErrLog = $"mp后台商户外部ID管理添加失败,原因:{addShop.Message}",
                                                                SyncStatus = Enum.LD.SyncStatus.Success,
                                                                SyncTime = DateTime.Now,
                                                            });
                                                        }
                                                    }
                                                    else
                                                    {
                                                        await AddCrmDataSyncLog(new CrmDataSyncLog
                                                        {
                                                            CrmShop = shop,
                                                            CrmShopCode = crmShopID,
                                                            McShopID = mpShopId,
                                                            MallID = item.mallID,
                                                            Name = shop.name,
                                                            IsHaveFloor = shop.IsHaveFloor,
                                                            IsHaveCommercialType = shop.IsHaveCommercialType,
                                                            SyncResult = true,
                                                            ErrLog = $"mp后台商户外部ID已存在",
                                                            SyncStatus = Enum.LD.SyncStatus.Success,
                                                            SyncTime = DateTime.Now,
                                                        });
                                                        continue;
                                                    }
                                                    await AddCrmDataSyncLog(new CrmDataSyncLog
                                                    {
                                                        CrmShop = shop,
                                                        CrmShopCode = shop.storeCode,
                                                        McShopID = mpShopId,
                                                        MallID = item.mallID,
                                                        Name = shop.name,
                                                        IsHaveFloor = shop.IsHaveFloor,
                                                        IsHaveCommercialType = shop.IsHaveCommercialType,
                                                        SyncResult = true,
                                                        ErrLog = "",
                                                        SyncStatus = Enum.LD.SyncStatus.Success,
                                                        SyncTime = DateTime.Now,
                                                    });
                                                    isSuccess = true;
                                                }
                                                else
                                                {
                                                    continue;
                                                }
                                                #endregion

                                                #endregion

                                                if (!isSuccess)
                                                {
                                                    await AddCrmDataSyncLog(new CrmDataSyncLog
                                                    {
                                                        CrmShop = shop,
                                                        CrmShopCode = shop.storeCode,
                                                        MallID = item.mallID,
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
                                            catch (Exception ex)
                                            {
                                                await AddCrmDataSyncLog(new CrmDataSyncLog
                                                {
                                                    CrmShop = shop,
                                                    CrmShopCode = shop.storeCode,
                                                    McShopID = 0,
                                                    MallID = item.mallID,
                                                    Name = shop.name,
                                                    IsHaveFloor = shop.IsHaveFloor,
                                                    IsHaveCommercialType = shop.IsHaveCommercialType,
                                                    SyncResult = false,
                                                    ErrLog = ex.Message,
                                                    SyncStatus = Enum.LD.SyncStatus.Success,
                                                    SyncTime = DateTime.Now,
                                                });
                                                continue;
                                            }

                                        }

                                        if (lastRecord == null)
                                        {
                                            lastRecord = new SyncRecord
                                            {
                                                Module = Enum.LD.SyncModule.Shop,
                                                LastSyncTime = getTime,
                                                MallID = item.mallID
                                            };
                                        }
                                        else
                                        {
                                            lastRecord.LastSyncTime = getTime;
                                        }
                                        await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == item.mallID && e.Module == Enum.LD.SyncModule.Shop, lastRecord, true);
                                    }
                                }
                            }
                        }
                    }
                };
            }));
        }

        private static async Task AddCrmDataSyncLog(CrmDataSyncLog crmDataSyncLog)
        {
            await crmShopSyncLogRepository.InsertAsync(crmDataSyncLog);
        }

        /// <summary>
        /// 调用3RD保存或更新商户信息
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="mallid"></param>
        /// <param name="method"></param>
        /// <returns></returns>
        public ApiResult<string> ExecMethod(OpenShopModel entity, long mallid, string method)
        {
            var param_update = Newtonsoft.Json.JsonConvert.SerializeObject(entity, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallid,
                Method = method,
                Args = new List<string> { param_update }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="method"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ApiResult<string>> invokeMallCardMethod(long mallid, string method, List<string> param)
        {
            var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallid,
                Method = method,
                Args = param
            })).ConfigureAwait(false);
            return result;
        }
        private async Task<ApiResult<string>> invokeMethod(long mallID, string methodName, object param)
        {
            return await invokeMallCardMethod(mallID, methodName, new List<string>() { JsonConvert.SerializeObject(param) });
        }

        /// <summary>
        /// 商户信息保存成功记录日志
        /// </summary>
        /// <param name="dataSyncLog"></param>
        public async void LogOK(CrmDataSyncLog dataSyncLog)
        {
            dataSyncLog.ErrLog = "";
            dataSyncLog.SyncStatus = Enum.LD.SyncStatus.Success;
            await MerchantSynchLogRepostory.InsertAsync(dataSyncLog);
        }

    }
}
