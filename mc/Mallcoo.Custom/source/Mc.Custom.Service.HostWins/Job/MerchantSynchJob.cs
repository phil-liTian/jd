using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BusinessModel;
using Mc.Custom.Entity.LD;
using Mc.Custom.Entity.MerchantSynchModel;
using Mc.Custom.MP.Repository;
using Mc.Custom.Service.HostWins.Model;
using Mc.Custom.Service.HostWins.Util;
using Mc.MVip.Contract.Model;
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
    public class MerchantSynchJob : IJob
    {
        private MLong_CustomRepostory<SyncRecord> syncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SyncRecord>>();
        private MLong_CustomRepostory<ShopFloorShip> shopFloorShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopFloorShip>>();
        private MLong_CustomRepostory<CrmDataSyncLog> MerchantSynchLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CrmDataSyncLog>>();
        private CommercialTypeShipRepository commercialTypeShipRepository => RepositoryContainer.Resolve<CommercialTypeShipRepository>();


        public  void Execute(IJobExecutionContext context)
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
            Mc.Util.LocalLog.GetInstance.LogInfo($"商户信息同步-{DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            // 此处的配置是 线上crm#私有crm#线下crm#是否同步商铺数据,线上crm#私有crm#线下crm#是否同步商铺数据,线上crm#私有crm#线下crm#是否同步商铺数据（不等于1为商户同步周期）
            var config_mallid_res = await Client.APIClient.GetInstance.GetMallExtentionConfigByKeyAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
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
                        foreach(var pno in arryPno)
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
                                                shop.operationType2 = default_comm_ship.Crm_Second_Code;
                                            #region 一级业态或者二级业态不存在的数据不同步
                                            if (string.IsNullOrEmpty(shop.operationType2) || string.IsNullOrEmpty(shop.operationType1))
                                            {
                                                await MerchantSynchLogRepostory.InsertAsync(new CrmDataSyncLog
                                                {
                                                    CrmShop = shop,
                                                    CrmShopCode = shop.storeCode,
                                                    SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                    MallID =item.mallid,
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
                                var floorid = floorShips.FirstOrDefault(x => x.Crm_Floor_Name== shop.floor)?.Mallcoo_Floor_ID;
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
                                    entity.BlockID = item.BlockConfig[item.Pno];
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
            var param_update = JsonConvert.SerializeObject(entity, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallid,
                Method = method,
                Args = new List<string> { param_update }
            });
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

    public class MerchantSynchModel
    {
        /// <summary>
        /// Mallid
        /// </summary>
        public long mallid { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime Begin { get; set; }
        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        public DateTime End { get; set; }
        /// <summary>
        /// 项目编号
        /// </summary>
        public string Pno { get; set; }
        /// <summary>
        /// 街区配置
        /// </summary>
        public Dictionary<string,int> BlockConfig { get; set; }
        /// <summary>
        /// 1：通过3rd获取业态
        /// 2：通过映射关系表获取业态
        /// </summary>
        public int? FormatType { get; set; }
    }
}
