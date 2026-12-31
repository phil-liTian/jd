using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.DataSync;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.Service.ContractModel.DataSyncModel;
using Mc.Custom.Entity.DataSync;
using Mc.Custom.Entity.InnerAuth;
using Mc.Custom.Entity.LD;
using Mc.Custom.Enum.DataSync;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Model;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service.ZoINa
{
    /// <summary>
    /// 
    /// </summary>
    public class ZoINaDataSyncService : BaseBusiness
    {
        private async Task<T> GetProjectConfigs<T>(string configKey) where T : class
        {
            var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10327,
                ConfigKey = configKey
            });
            if (mallExtentionConfig.Code != 1)
            {
                return default(T);
            }
            var configs = mallExtentionConfig.Data.ConfigValue.ToJsonObject<T>();
            return configs;
        }
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();
        private ProjectDataSyncLogRepostory DBProjectSync => RepositoryContainer.Resolve<ProjectDataSyncLogRepostory>();
        private CommercialDataSyncLogRepostory DBCommercialSync => RepositoryContainer.Resolve<CommercialDataSyncLogRepostory>();
        private ShopDataSyncLogRepostory DBShopSync => RepositoryContainer.Resolve<ShopDataSyncLogRepostory>();
        private MLong_CustomRepostory<CommercialTypeShip> commercialTypeShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CommercialTypeShip>>();
        private MLong_CustomRepostory<SyncRecord> syncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SyncRecord>>();
        private MLong_CustomRepostory<ShopFloorShip> DBShopFloorRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopFloorShip>>();
        private static MLong_CustomRepostory<WYOrganization> wyOrganizationRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WYOrganization>>();
        
        /// <summary>
        /// 岗位
        /// </summary>
        private static MLong_CustomRepostory<WYPosition> wyPositionRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WYPosition>>();
        /// <summary>
        /// 人员
        /// </summary>
        private static MLong_CustomRepostory<WYEmployee> wyEmployeeRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WYEmployee>>();
        private static MLong_CustomRepostory<WYEmployeeRelationShip> wyEmployeeRelationShip => RepositoryContainer.Resolve<MLong_CustomRepostory<WYEmployeeRelationShip>>();
        
        /// <summary>
        /// 项目同步
        /// </summary>
        /// <returns></returns>
        public async Task ProjectDataSync()
        {
            await doService(Task.Run(async () =>
            {
                var config = await GetProjectConfigs<ProjectConfig>("ZoINaProjectSync_Extention");
                if (config == null || config.MallID == 0 || config.SubGroupID == 0)
                {
                    return;
                }
                #region 商场项目同步

                List<ProjectInfoModel> projects = new List<ProjectInfoModel>();
                int pageSize = 50, pageIndex = 1;
                bool again = true;

                do
                {
                    var result = await invokeMethod(config.MallID, "GetBusinessOperatingProjectList", (pageIndex++).ToString());
                    if (result.Code != 1)
                    {
                        again = false;
                    }
                    if (string.IsNullOrEmpty(result.Data))
                    {
                        again = false;
                    }
                    var projectInfos = result.Data.ToJsonObject<List<ProjectInfoModel>>();
                    if (projectInfos == null || !projectInfos.Any())
                    {
                        again = false;
                    }
                    else
                    {
                        projectInfos.ForEach(s => { s.GroupID = config.GroupID; s.SubGroupID = config.SubGroupID; });
                        projects.AddRange(projectInfos);
                        if (projectInfos.Count < pageSize)
                        {
                            again = false;
                        }
                    }
                } while (again);
                if (projects.Any())
                {
                    foreach (var project in projects)
                    {
                        var projectInfo = new
                        {
                            OutMallID = project.ProjectCode,
                            MallName = project.ProjectShortName,
                            GroupID = project.GroupID,
                            SubGroupID = project.SubGroupID,
                            Address = project.Address,
                            City = project.City,
                            District = project.District,
                            Telphone = project.Telphone,
                            Desc = project.Desc
                        }.ToJson();
                        long privateMid = 0, mallID = 0;
                        ProjectDataSyncLog projectDataSyncLog = new ProjectDataSyncLog()
                        {
                            ProjectCode = project.ProjectCode,
                            ProjectName = project.ProjectShortName
                        };
                        var syncLog = await DBProjectSync.GetSyncLog(project.ProjectCode);
                        if (syncLog == null)
                        {
                            #region crm添加项目
                            var resultCrm = await invokeMethod(config.MallID, "CreateProject", projectInfo);
                            projectDataSyncLog.OfflineErrMsg = resultCrm.Message;
                            privateMid = resultCrm.Data.ToLong();
                            projectDataSyncLog.PrivateMid = privateMid;
                            if (privateMid != 0)
                            {
                                projectDataSyncLog.OfflineSyncStatus = Enum.DataSync.DataSyncStatus.Success;
                            }
                            else
                            {
                                projectDataSyncLog.OfflineSyncStatus = Enum.DataSync.DataSyncStatus.Fail;
                            }

                            #endregion

                            var createMall = await Mc.Mall.Client.APIClient.GetInstance.CreateMallApplication(new Mall.Service.ContractModel.MallApplicationModel()
                            {
                                MallName = project.ProjectShortName,
                                MainID = project.ProjectCode,
                                PrivateCRMMallID = privateMid
                            });
                            if (createMall.Code == 1)
                            {
                                mallID = createMall.Data?.MallID ?? 0;
                            }
                            if (createMall.Code == 3)
                            {
                                mallID = createMall.Data?.MallID ?? 0;
                            }
                            projectDataSyncLog.MallID = mallID;
                            projectDataSyncLog.OnlineSyncStatus = mallID == 0 ? Enum.DataSync.DataSyncStatus.Fail : Enum.DataSync.DataSyncStatus.Success;
                            projectDataSyncLog.OnlineErrMsg = createMall.Message;
                            await DBProjectSync.CreateSyncLog(projectDataSyncLog);
                        }
                        else
                        {
                            if (project.ProjectShortName != syncLog.ProjectName)
                            {
                                var response = Mc.Mall.Client.APIClient.GetInstance.UpdateMallInfo(new Mall.Service.ContractModel.UpdateMallInfoRequest()
                                {
                                    MallInfo = new Mall.Service.ContractModel.MallInfoModel()
                                    {
                                        MallID = syncLog.MallID,
                                        MallName = project.ProjectShortName,
                                        City = project.City,
                                        District = project.District
                                    }
                                });
                                syncLog.ProjectCode = project.ProjectCode;
                                syncLog.ProjectName = project.ProjectShortName;
                                syncLog.OnlineSyncStatus = response.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                syncLog.OnlineErrMsg = response.Message;
                                await DBProjectSync.UpdateSyncLog(syncLog);
                            }
                            else
                            {
                                syncLog.OnlineSyncStatus = Enum.DataSync.DataSyncStatus.Success;
                                syncLog.Desc = "项目名称未发生改变";
                                await DBProjectSync.UpdateSyncLog(syncLog);
                            }
                        }
                    }
                }

                #endregion
            }));

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task CommercialDataSync()
        {
            await doService(Task.Run(async () =>
            {
                var config = await GetProjectConfigs<List<ProjectConfig>>("ZoINaCommercialSync_Extention");
                if (config == null || !config.Any())
                {
                    return;
                }
                foreach (var item in config)
                {
                    if (item.PrivateMallID == 0)
                    {
                        continue;
                    }
                    #region 业态
                    var commercialResult = await invokeMethod(item.MallID, "GetZoINaCommercial", "");
                    if (commercialResult.Code == 1)
                    {
                        var commercialInfoModels = commercialResult.Data.ToJsonObject<List<CommercialInfoModel>>();
                        if (commercialInfoModels == null)
                        {
                            continue;
                        }
                        foreach (var commercial in commercialInfoModels)
                        {
                            try
                            {
                                List<CommercialDataSyncLog> syncLogs = new List<CommercialDataSyncLog>();
                                CommercialDataSyncLog syncLog1 = new CommercialDataSyncLog()
                                {
                                    MallID = item.MallID,
                                    PrivateMid = item.PrivateMallID,
                                    CommercialCode = commercial.CommercialCode,
                                    CommercialID = commercial.CommercialID,
                                    CommercialName = commercial.CommercialTitle,
                                    CommercialLevel = commercial.CommercialLevel
                                };
                                #region  一级业态

                                #region Crm 业态信息
                                var crmCommercial1Data = new
                                {
                                    MallID = item.PrivateMallID,
                                    Level = commercial.CommercialLevel,
                                    Name = commercial.CommercialTitle,
                                    ThirdMallCategoryID = commercial.CommercialCode,
                                    Status = 1
                                }.ToJson();
                                var crmCategory1 = await invokeMethod(item.MallID, "MallCategoryAddModify", crmCommercial1Data);
                                syncLog1.OfflineSyncStatus = crmCategory1.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                syncLog1.OfflineErrMsg = crmCategory1.Message;
                                syncLog1.OfflineCommercialID = crmCategory1.Data;
                                #endregion

                                #region MP 业态信息

                                int parentID = 0;
                                var dataSyncLog = await DBCommercialSync.GetSyncLog(item.MallID, commercial.CommercialCode);
                                if (dataSyncLog == null)
                                {
                                    var insert = await Mc.Mall.Client.APIClient.GetInstance.InsertMallCategoryAsync(new Mall.Service.ContractModel.InsertMallCateRequest()
                                    {
                                        MallID = item.MallID,
                                        Name = commercial.CommercialTitle,
                                        Order = 1
                                    });
                                    if (insert.Code == 1)
                                    {
                                        parentID = insert.Data?.ID ?? 0;
                                    }
                                    syncLog1.OnlineSyncStatus = insert.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                    syncLog1.OnlineErrMsg = insert.Message;
                                    syncLog1.OnlineCommercialID = insert.Data?.ID.ToString();
                                    syncLogs.Add(syncLog1);
                                }
                                else
                                {
                                    var update = await Mc.Mall.Client.APIClient.GetInstance.UpdateMallCategoryAsync(new Mall.Service.ContractModel.UpdateMallCateRequest()
                                    {
                                        ID = dataSyncLog.OnlineCommercialID.ToInt(),
                                        MallID = item.MallID,
                                        Name = commercial.CommercialTitle
                                    });
                                    if (update.Code == 1)
                                    {
                                        dataSyncLog.OnlineCommercialID = update.Data.ID.ToString();
                                        parentID = update.Data.ID;
                                    }
                                    //更新日志表信息
                                    dataSyncLog.LastSyncTime = DateTime.Now;
                                    dataSyncLog.CommercialName = commercial.CommercialTitle;
                                    dataSyncLog.CommercialCode = commercial.CommercialCode;
                                    dataSyncLog.CommercialID = commercial.CommercialID;
                                    dataSyncLog.CommercialLevel = commercial.CommercialLevel;
                                    dataSyncLog.OnlineSyncStatus = update.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                    dataSyncLog.OnlineErrMsg = update.Message;
                                    await DBCommercialSync.UpdateSyncLog(dataSyncLog);
                                }

                                #endregion

                                #endregion

                                #region 二级业态
                                foreach (var commercial2 in commercial.SubCommercial)
                                {
                                    CommercialDataSyncLog syncLog2 = new CommercialDataSyncLog()
                                    {
                                        MallID = item.MallID,
                                        PrivateMid = item.PrivateMallID,
                                        CommercialCode = commercial2.CommercialCode,
                                        CommercialID = commercial2.CommercialID,
                                        CommercialName = commercial2.CommercialTitle,
                                        CommercialLevel = commercial2.CommercialLevel,
                                        ParentCommercialCode = commercial.CommercialCode,
                                        ParentOnlineCommercialID = parentID.ToString(),
                                        ParentCommercialName = commercial.CommercialTitle,
                                        ParentOfflineCommercialID = syncLog1.OfflineCommercialID
                                    };

                                    #region Crm 业态信息
                                    var crmCommercial2Data = new
                                    {
                                        MallID = item.PrivateMallID,
                                        Level = commercial2.CommercialLevel,
                                        Name = commercial2.CommercialTitle,
                                        ThirdMallCategoryID = commercial2.CommercialCode,
                                        Status = 1,
                                        ParentThirdMallCategoryID = commercial.CommercialCode
                                    }.ToJson();
                                    var crmCategory2 = await invokeMethod(item.MallID, "MallCategoryAddModify", crmCommercial2Data);
                                    syncLog2.OfflineSyncStatus = crmCategory2.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                    syncLog2.OfflineErrMsg = crmCategory2.Message;
                                    syncLog2.OfflineCommercialID = crmCategory2.Data;
                                    #endregion

                                    #region MP 业态信息
                                    var dataSyncLog2 = await DBCommercialSync.GetSyncLog(item.MallID, commercial2.CommercialCode);
                                    if (dataSyncLog2 == null)
                                    {
                                        var insert2 = await Mc.Mall.Client.APIClient.GetInstance.InsertMallCategoryAsync(new Mall.Service.ContractModel.InsertMallCateRequest()
                                        {
                                            MallID = item.MallID,
                                            Name = commercial2.CommercialTitle,
                                            Order = 1,
                                            ParentID = parentID
                                        });
                                        syncLog2.OnlineSyncStatus = insert2.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                        syncLog2.OnlineErrMsg = insert2.Message;
                                        syncLog2.OnlineCommercialID = insert2.Code == 1 ? (insert2.Data?.ID ?? 0).ToString() : "";
                                        syncLogs.Add(syncLog2);
                                    }
                                    else
                                    {
                                        var update = await Mc.Mall.Client.APIClient.GetInstance.UpdateMallCategoryAsync(new Mall.Service.ContractModel.UpdateMallCateRequest()
                                        {
                                            ID = dataSyncLog2.OnlineCommercialID.ToInt(),
                                            MallID = item.MallID,
                                            Name = commercial2.CommercialTitle
                                        });
                                        if (update.Code == 1)
                                        {
                                            dataSyncLog2.OnlineCommercialID = update.Data.ID.ToString();
                                        }
                                        dataSyncLog2.OnlineSyncStatus = update.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                        dataSyncLog2.OnlineErrMsg = update.Message;
                                        dataSyncLog2.LastSyncTime = DateTime.Now;
                                        dataSyncLog2.CommercialName = commercial2.CommercialTitle;
                                        dataSyncLog2.CommercialName = commercial2.CommercialTitle;
                                        dataSyncLog2.CommercialCode = commercial2.CommercialCode;
                                        dataSyncLog2.CommercialID = commercial2.CommercialID;
                                        dataSyncLog2.CommercialLevel = commercial2.CommercialLevel;
                                        dataSyncLog2.ParentCommercialCode = commercial.CommercialCode;
                                        dataSyncLog2.ParentCommercialName = commercial.CommercialTitle;
                                        dataSyncLog2.ParentOnlineCommercialID = parentID.ToString();
                                        await DBCommercialSync.UpdateSyncLog(dataSyncLog2);
                                    }
                                    #endregion
                                }
                                #endregion

                                await DBCommercialSync.CreateSyncLogS(syncLogs);
                            }
                            catch (Exception ex)
                            {
                                continue;
                            }
                        }
                    }
                    #endregion
                }
            }));
        }

        /// <summary>
        /// 商户信息同步
        /// </summary>
        /// <returns></returns>
        public async Task ShopDataSync()
        {
            await doService(Task.Run(async () =>
            {
                var configs = await GetProjectConfigs<List<ShopConfig>>("ZoINaShopSync_Extention");
                if (configs == null || !configs.Any())
                {
                    return;
                }
                Dictionary<string, string> dic = new Dictionary<string, string>()
                 {
                         { "320600-2019-013","【彩虹漾】"},
                         { "320600-2019-011","【B座】"},
                         { "320600-2019-010","【A座】"},
                         { "320600-2019-012","【C座】"}
                 };

                var syncToPrivateCRMCnf = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = 10327,
                    ConfigKey = "SyncToPrivateCRM"
                });
                
                foreach (var item in configs)
                {
                    var floorShips = await DBShopFloorRepostory.GetListAsync(s => s.MallID == item.MallID);
                    #region 商户 楼层
                    var privateMid = item.PrivateMallID;
                    var projectDataSyncLog = await DBProjectSync.GetSyncLog(item.MallID);
                    if (projectDataSyncLog != null)
                    {
                        privateMid = projectDataSyncLog.PrivateMid;
                    }
                    List<ShopInfoModel> shopInfoModels = new List<ShopInfoModel>();
                    foreach (var name in item.ItemNames)
                    {
                        int pageSize = 50, pageIndex = 1; var getAgain = true;
                        do
                        {
                            var shopList = await invokeMethod(item.MallID, "GetZoINaShopList", name, pageSize.ToString(), (pageIndex++).ToString());
                            if (shopList.Code == 1)
                            {
                                var shopInfos = shopList.Data.ToJsonObject<List<ShopInfoModel>>();
                                if (shopInfos == null || !shopInfos.Any())
                                {
                                    getAgain = false;
                                }
                                else
                                {
                                    if (item.MallID == 11750 && dic.ContainsKey(name))
                                    {
                                        shopInfos.ForEach(s => s.ShopName += dic[name]);
                                    }
                                    shopInfoModels.AddRange(shopInfos);
                                    if (shopInfos.Count < pageSize)
                                    {
                                        getAgain = false;
                                    }
                                }
                            }
                            else
                            {
                                getAgain = false;
                            }
                        } while (getAgain);
                    }

                    if (shopInfoModels != null)
                    {
                        foreach (var shop in shopInfoModels)
                        {
                            List<Mall.Service.ContractModel.ShopFloor> shopFloors = null;
                            if (floorShips != null && floorShips.Any() && floorShips.Any(s => shop.Floors.Any(x => x.FloorName == s.Crm_Floor_ID)))
                            {
                                shopFloors = shop.Floors.Select(s => new Mall.Service.ContractModel.ShopFloor()
                                {
                                    FloorName = s.FloorName,
                                    DoorNo = s.DoorNo,
                                    DelLoc = false,
                                    FloorID = floorShips.FirstOrDefault(x => x.Crm_Floor_ID == s.FloorName).Mallcoo_Floor_ID.ToInt()
                                }).ToList();
                            }
                            ShopDataSyncLog syncLog = new ShopDataSyncLog()
                            {
                                MallID = item.MallID,
                                PrivateMid = privateMid,
                                ShopName = shop.ShopName,
                                ShopCode = shop.ShopCode,
                                CommercialCode = shop.CommercialCode,
                                CommercialName = shop.CommercialTypeName,
                                ParentCommercialCode = shop.ParentCommercialCode,
                                ParentCommercialName = shop.ParentCommercialTypeName,
                                OfflineShopID = 0
                            };
                            var crmShopData = new
                            {
                                MallID = privateMid,
                                Name = HttpUtility.UrlDecode(shop.ShopName),
                                ShopType = 1,
                                ThirdShopID = shop.ShopCode,
                                Status = shop.ShopActive,
                                ThirdMallCategoryID = shop.CommercialCode,
                                Address = shop.Address,
                                Desc = shop.Introduction
                            }.ToJson();
                            //同步私有crm
                            var crmShopID = "";
                            var shopDataSync = await DBShopSync.GetSyncLog(item.MallID, shop.ShopCode);
                            if (syncToPrivateCRMCnf.Code == 0)
                            {
                                var crmShopResult = await invokeMethod(item.MallID, "ShopAddModify", crmShopData);
                                crmShopID = crmShopResult.Data;
                                syncLog.OfflineShopID = crmShopID.ToLong();
                                syncLog.OfflineErrMsg = crmShopResult.Message;
                                syncLog.OfflineSyncStatus = crmShopResult.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                            }
                            int? commercial1ID = null, commercial2ID = null;
                            var commercial = await DBCommercialSync.GetSyncLog(item.MallID, shop.CommercialCode);//二级业态
                            if (commercial != null && !commercial.OnlineCommercialID.IsNullOrWhiteSpace())
                            {
                                commercial2ID = commercial.OnlineCommercialID.ToInt();
                                syncLog.OnlineCommercialID = commercial.OnlineCommercialID;
                            }
                            var commercial2 = await DBCommercialSync.GetSyncLog(item.MallID, shop.ParentCommercialCode);//一级业态
                            if (commercial2 != null && !commercial2.OnlineCommercialID.IsNullOrWhiteSpace())
                            {
                                commercial1ID = commercial2.OnlineCommercialID.ToInt();
                                syncLog.ParentOnlineCommercialID = commercial2.OnlineCommercialID;
                            }

                            #region 添加或修改mp后台商户信息
                            if (shopDataSync == null)
                            {
                                var getShopInfo = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                                {
                                    MallID = item.MallID,
                                    ShopCode = crmShopID,
                                    MainID = shop.ShopCode,
                                    IsIgoredStatus = true,
                                });
                                if (getShopInfo.Code != 1)
                                {
                                    var addShopField = await Mc.Mall.Client.APIClient.GetInstance.AddShopField(new Mall.Service.ContractModel.AddShopFieldRequest()
                                    {
                                        MallID = item.MallID,
                                        Name = HttpUtility.UrlDecode(shop.ShopName),
                                        Area = double.Parse(shop.ShopArea),
                                        ShopCode = crmShopID.NullDefVal(shop.ShopCode),
                                        Address = shop.Address,
                                        ShopType = Mall.Enum.ShopType.Noraml,
                                        Status = shop.ShopActive == 1 ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed,
                                        CommercialTypeID = commercial1ID,
                                        SubCommercialTypeID = commercial2ID,
                                        ShopFloorList = shopFloors,
                                        Desc = shop.Introduction,
                                        MainID = shop.ShopCode
                                    });
                                    syncLog.OnlineErrMsg = addShopField.Message;
                                    syncLog.OnlineShopID = addShopField.Data?.ShopID ?? 0;
                                    syncLog.OnlineSyncStatus = addShopField.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                    await DBShopSync.CreateSyncLog(syncLog);
                                }
                                else
                                {
                                    var updateShop = await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(new Mall.Service.ContractModel.UpdateShopFieldRequest()
                                    {
                                        MallID = item.MallID,
                                        ShopID = getShopInfo.Data.ShopID,
                                        Name = HttpUtility.UrlDecode(shop.ShopName),
                                        Area = double.Parse(shop.ShopArea),
                                        ShopCode = crmShopID.NullDefVal(shop.ShopCode),
                                        Address = shop.Address,
                                        ShopType = Mall.Enum.ShopType.Noraml,
                                        Status = shop.ShopActive == 1 ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed,
                                        CommercialTypeID = commercial1ID,
                                        SubCommercialTypeID = commercial2ID,
                                        //ShopFloorList = shopFloors,
                                        Desc = shop.Introduction,
                                        MainID = shop.ShopCode
                                    });
                                    syncLog.OnlineErrMsg = updateShop.Message;
                                    syncLog.OnlineShopID = updateShop.Data?.ShopID ?? 0;
                                    syncLog.OnlineSyncStatus = updateShop.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                    await DBShopSync.CreateSyncLog(syncLog);
                                }
                            }
                            else
                            {
                                // 修改商户信息
                                var mpShopId = shopDataSync.OnlineShopID;
                                var updateShop = await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(new Mall.Service.ContractModel.UpdateShopFieldRequest()
                                {
                                    MallID = item.MallID,
                                    ShopID = mpShopId,
                                    Name = HttpUtility.UrlDecode(shop.ShopName),
                                    Area = double.Parse(shop.ShopArea),
                                    ShopCode = crmShopID.NullDefVal(shop.ShopCode),
                                    Address = shop.Address,
                                    ShopType = Mall.Enum.ShopType.Noraml,
                                    Status = shop.ShopActive == 1 ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed,
                                    CommercialTypeID = commercial1ID,
                                    SubCommercialTypeID = commercial2ID,
                                    //ShopFloorList = shopFloors,
                                    Desc = shop.Introduction,
                                    MainID = shop.ShopCode
                                });
                                shopDataSync.OfflineShopID = syncLog.OfflineShopID;
                                shopDataSync.OfflineErrMsg = syncLog.OfflineErrMsg;
                                shopDataSync.OfflineSyncStatus = syncLog.OfflineSyncStatus;
                                shopDataSync.OnlineErrMsg = updateShop.Message;
                                shopDataSync.OnlineShopID = updateShop.Data?.ShopID ?? 0;
                                shopDataSync.OnlineSyncStatus = updateShop.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                                shopDataSync.ShopName = shop.ShopName;
                                shopDataSync.ShopCode = shop.ShopCode;
                                shopDataSync.CommercialCode = shop.CommercialCode;
                                shopDataSync.CommercialName = shop.CommercialTypeName;
                                shopDataSync.ParentCommercialCode = shop.ParentCommercialCode;
                                shopDataSync.ParentCommercialName = shop.ParentCommercialTypeName;
                                await DBShopSync.UpdateSyncLog(shopDataSync);
                            }
                            #endregion

                        }
                    }
                    #endregion
                }
            }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task UpdateShopDataStatus()
        {
            await doService(Task.Run(async () =>
            {
                var configs = await GetProjectConfigs<List<ShopConfig>>("ZoINaUpdateShop_Extention");
                if (configs == null || !configs.Any())
                {
                    return;
                }
                foreach (var item in configs)
                {
                    #region
                    var privateMid = item.PrivateMallID;
                    List<ShopInfoModel> shopInfoModels = new List<ShopInfoModel>();

                    foreach (var name in item.ItemNames)
                    {
                        int pageSize = 50, pageIndex = 1; var getAgain = true;
                        do
                        {
                            var shopList = await invokeMethod(item.MallID, "GetZoINaShopList", name, pageSize.ToString(), (pageIndex++).ToString());
                            if (shopList.Code == 1)
                            {
                                var shopInfos = shopList.Data.ToJsonObject<List<ShopInfoModel>>();
                                if (shopInfos == null || !shopInfos.Any())
                                {
                                    getAgain = false;
                                }
                                else
                                {
                                    shopInfoModels.AddRange(shopInfos);
                                    if (shopInfos.Count < pageSize)
                                    {
                                        getAgain = false;
                                    }
                                }
                            }
                            else
                            {
                                getAgain = false;
                            }
                        } while (getAgain);
                    }

                    if (shopInfoModels != null)
                    {
                        List<string> ShopCodes = new List<string>();
                        var shopDataSyncs = await DBShopSync.GetSyncLogs(item.MallID, DataSyncStatus.None, DataSyncStatus.None);
                        foreach (var log in shopDataSyncs)
                        {
                            if (shopInfoModels.Any(s => s.ShopCode == log.ShopCode))
                            {
                                if (ShopCodes.Contains(log.ShopCode))
                                {
                                    continue;
                                }
                                else
                                {
                                    ShopCodes.Add(log.ShopCode);
                                }
                                var crmShopData = new
                                {
                                    MallID = privateMid,
                                    Name = HttpUtility.UrlDecode(log.ShopName),
                                    ShopType = 1,
                                    ThirdShopID = log.ShopCode,
                                    Status = 1,
                                    ThirdMallCategoryID = log.CommercialCode
                                }.ToJson();
                                //同步私有crm
                                var crmShopResult = await invokeMethod(item.MallID, "ShopAddModify", crmShopData);
                                var response = Mc.Mall.Client.APIClient.GetInstance.UpdateShopStatus(new Mall.Service.ContractModel.UpdateShopStatusRequest()
                                {
                                    MallID = item.MallID,
                                    ShopID = log.OnlineShopID,
                                    Status = Mall.Service.ContractModel.ShopStatus.Normal
                                });
                                log.OfflineSyncStatus = crmShopResult.Code == 1 ? DataSyncStatus.Success : DataSyncStatus.Fail;
                                log.OnlineSyncStatus = response.Code == 1 ? DataSyncStatus.Success : DataSyncStatus.Fail;
                                log.Desc = "";
                                await DBShopSync.UpdateSyncLog(log);
                            }
                            else
                            {
                                await DBShopSync.DeleteOneAsync(s => s.ID == log.ID);
                            }

                        }
                    }
                    #endregion
                }
            }));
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="methodName"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<ApiResult<string>> invokeMethod(long mallID, string methodName, string param)
        {
            return await invokeMallCardMethod(mallID, methodName, new List<string>() { param });
        }

        private async Task<ApiResult<string>> invokeMethod(long mallID, string methodName, string param, string param2, string param3)
        {
            return await invokeMallCardMethod(mallID, methodName, new List<string>() { param, param2, param3 });
        }


        #region SSO
        private static readonly long RelatedGroupID = (CommonService.EnvironmentType == "0" ? 5 : 1685);

        /// <summary>
        /// 组织部门同步
        /// </summary>
        /// <returns></returns>
        public async Task SyncOrganizations()
        {
            // 集团ID
            var groupId = RelatedGroupID;

            //await wyOrganizationRepo.DeleteManyAsync(e => e.RelatedID == 5);
            //await wyPositionRepo.DeleteManyAsync(e => e.RelatedID == 5);
            //await wyEmployeeRepo.DeleteManyAsync(e => e.RelatedID == 5);

            //await wyOrganizationRepo.UpdateManyAsync(e => e.RelatedID == 167, Builders<WYOrganization>.Update.Set(e => e.RelatedID, 5));
            //await wyPositionRepo.UpdateManyAsync(e => e.RelatedID == 167, Builders<WYPosition>.Update.Set(e => e.RelatedID, 5));
            //await wyEmployeeRepo.UpdateManyAsync(e => e.RelatedID == 167, Builders<WYEmployee>.Update.Set(e => e.RelatedID, 5));

            // 最后一次更新时间
            var isFirstSync = false;
            var lastRecord = await syncRecordRepository.GetAsync(e => e.MallID == groupId && e.Module == Enum.LD.SyncModule.OriganizationData);
            if (lastRecord == null)
            {
                isFirstSync = true;
                lastRecord = new SyncRecord
                {
                    MallID = groupId,
                    Module = Enum.LD.SyncModule.OriganizationData,
                    LastSyncTime = DateTime.Now
                };
            }
            
           // await wyOrganizationRepo.UpdateOneAsync(e=>e.OrgID == "1000000001",Builders<WYOrganization>.Update.Set(e=>e.Status,Mall.Enum.Status.Deleted));

            // 异步更新
            new Task(async () =>
            {
                var pageIndex = 1;
                var endTime = lastRecord.LastSyncTime;
                if (endTime < DateTime.Now)
                    endTime = DateTime.Now;
                var isover = false;
                do
                {
                    var orgsRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 11756,
                        Method = "sso_QueryOrganizations",
                        Args = new List<string> { isFirstSync ? "" : lastRecord.LastSyncTime.ToString("yyyy-MM-dd HH:mm:ss"), pageIndex.ToString(), "20" }
                    })).ConfigureAwait(false);
                    if (orgsRes.Code == -1 || orgsRes.Data == null)
                    {
                        isover = true;
                        break;
                    }
                    orgsRes.Data = orgsRes.Data.Trim('"');
                    var ssoOrgs = orgsRes.Data.ToObject<List<WeaverSSOResult<HPSOrganizationModel>>>();
                    if (ssoOrgs == null || ssoOrgs.Count == 0)
                    {
                        isover = true;
                        break;
                    }
                    
                    try
                    {
                        pageIndex++;
                        foreach (var org_item in ssoOrgs)
                        {
                            var org = org_item.mainTable;
                            // 只保留中南置地
                            if (!org.descr254.Replace(" ", "").Contains("一元股份-") 
                                && org.deptid != "1000002139")
                            {
                                continue;
                            }

                            var wyorg = await wyOrganizationRepo.GetAsync(e => e.RelatedID == groupId && e.OrgID == org.deptid);
                            var status = (org.eff_STATUS == "A") ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed;
                            if (string.IsNullOrWhiteSpace(org.hps_DEPT_TYPE))
                                org.hps_DEPT_TYPE = "";
                            if (string.IsNullOrWhiteSpace(org.part_DEPTID_CHN))
                                org.part_DEPTID_CHN = "";

                            if (wyorg == null)
                            {
                                wyorg = new WYOrganization
                                {
                                    IsDel = false,
                                    CreateTime = DateTime.Now,
                                    CreatorID = 0,
                                    Creator = "自动同步",
                                    OrgID = org.deptid,
                                    OrgName = org.descr,
                                    OrgLevel = Enum.InnerAuth.OrgLevel.Unknow,
                                    Status = status,
                                    UpdateTime = DateTime.Now,
                                    LastUpdateTime = org.lastupddttm,
                                    Updator = "",
                                    DeptLevel = org.hps_DEPT_TYPE,
                                    DeptType = org.descr1,
                                    FullOrg = org.descr254,
                                    SuperiorHid = org.deptid == "1000002139" ? "": org.part_DEPTID_CHN,
                                    RelatedID = groupId,
                                };
                                await wyOrganizationRepo.InsertAsync(wyorg);
                            }
                            else if (wyorg.LastUpdateTime < org.lastupddttm)
                            {
                                wyorg.OrgName = org.descr;
                                wyorg.Status = status;
                                wyorg.DeptLevel = org.hps_DEPT_TYPE;
                                wyorg.DeptType = org.descr1;
                                wyorg.LastUpdateTime = org.lastupddttm;
                                wyorg.SuperiorHid = org.deptid == "1000002139" ? "" : org.part_DEPTID_CHN;
                                wyorg.UpdateTime = DateTime.Now;
                                wyorg.UpdatorID = 0;
                                wyorg.Updator = "自动同步更新";
                                wyorg.RelatedID = groupId;
                                wyorg.FullOrg = org.descr254;
                                await wyOrganizationRepo.UpdateOneAsync(e => e.ID == wyorg.ID, wyorg);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.ToString(),
                            Type = Enum.Logs.BusinessLogType.BusinessLog,
                            TypeName = Enum.Logs.BusinessLogType.BusinessLog.GetDesc()
                        });
                    }
                }
                while (!isover);
                lastRecord.LastSyncTime = endTime;
                await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == lastRecord.MallID && e.Module == Enum.LD.SyncModule.OriganizationData, lastRecord, true);
            }).Start();
        }

        /// <summary>
        /// 同步用户
        /// </summary>
        /// <returns></returns>
        public async Task SyncEmployee()
        {
            // 集团ID
            var groupId = RelatedGroupID;
            // 最后一次更新时间
            var isFirstSync = false;
            var lastRecord = await syncRecordRepository.GetAsync(e => e.MallID == groupId && e.Module == Enum.LD.SyncModule.EmployeeData);
            if (lastRecord == null)
            {
                isFirstSync = true;
                lastRecord = new SyncRecord
                {
                    MallID = groupId,
                    Module = Enum.LD.SyncModule.EmployeeData,
                    LastSyncTime = DateTime.Now
                };
            }

            // 异步更新
            new Task(async () =>
            {
                var pageIndex = 1;
                var endTime = lastRecord.LastSyncTime;
                if (endTime < DateTime.Now)
                    endTime = DateTime.Now;
                var isover = false;
                do
                {
                    var orgsRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 11756,
                        Method = "sso_QueryEmployees",
                        Args = new List<string> { isFirstSync ? "" : lastRecord.LastSyncTime.ToString("yyyy-MM-dd HH:mm:ss"), pageIndex.ToString(), "20" }
                    })).ConfigureAwait(false);
                    if (orgsRes.Code == -1 || orgsRes.Data == null)
                    {
                        isover = true;
                        break;
                    }
                    orgsRes.Data = orgsRes.Data.Trim('"')
                    .Replace("\\\\\"", "");
                    var ssoOrgs = orgsRes.Data.ToObject<List<WeaverSSOResult<HPSEmployeeModel>>>();
                    if (ssoOrgs == null || ssoOrgs.Count == 0)
                    {
                        isover = true;
                        break;
                    }
                    
                    ssoOrgs = ssoOrgs.OrderBy(e => e.mainTable.lastupddttm).ToList();
                    try
                    {
                        pageIndex++;
                        foreach (var employeeTP in ssoOrgs)
                        {
                            var employee = employeeTP.mainTable;
                            //获取岗位元数据
                            var status = employee.eff_STATUS == "A" ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed;
                            var wyemployees = await wyEmployeeRepo.GetListAsync(e => e.EmployeeID == employee.emplid && e.RelatedID == groupId);
                            if (wyemployees == null || wyemployees.Count == 0)
                            {
                                var wyemployee = new WYEmployee
                                {
                                    IsDel = false,
                                    CreateTime = DateTime.Now,
                                    CreatorID = 0,
                                    Creator = "自动同步",
                                    EmployeeID = employee.emplid,
                                    EmployeeCode = employee.hps_EMPL_CODE,
                                    EmployeeName = employee.name,
                                    AccountName = employee.hps_RESERVE,
                                    LastUpdateTime = employee.lastupddttm,
                                    Gender = employee.sex,
                                    Status = status,
                                    UpdateTime = DateTime.Now,
                                    Mobile = employee.phone1,
                                    Updator = "自动同步",
                                    RelatedID = groupId,
                                };
                                await wyEmployeeRepo.InsertAsync(wyemployee);
                            }
                            else
                            {
                                //wyemployee.EmployeeID = employee.emplid;
                                //wyemployee.EmployeeCode = employee.hps_EMPL_CODE;
                                //wyemployee.EmployeeName = employee.name;
                                //wyemployee.AccountName = employee.hps_RESERVE;
                                //wyemployee.Gender = employee.sex;
                                //wyemployee.Status = status;
                                //wyemployee.LastUpdateTime = employee.lastupddttm;
                                //wyemployee.UpdateTime = DateTime.Now;
                                //wyemployee.Updator = "自动同步更新";
                                //wyemployee.Mobile = employee.phone1;
                                var updator = Builders<WYEmployee>.Update.Set(e => e.EmployeeCode, employee.hps_EMPL_CODE)
                                    .Set(e => e.EmployeeCode, employee.name)
                                    .Set(e => e.EmployeeName, employee.hps_EMPL_CODE)
                                    .Set(e => e.AccountName, employee.hps_RESERVE)
                                    .Set(e => e.Mobile, employee.phone1);
                                if(status != Mall.Enum.Status.Normal)
                                {
                                    updator = updator.Set(e => e.Status, status);
                                }
                                await wyEmployeeRepo.UpdateManyAsync(e=> e.EmployeeID == employee.emplid && e.RelatedID == groupId,updator);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.ToString(),
                            Type = Enum.Logs.BusinessLogType.BusinessLog,
                            TypeName = Enum.Logs.BusinessLogType.BusinessLog.GetDesc()
                        });
                    }
                }
                while (!isover);
                lastRecord.LastSyncTime = endTime;
                await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == lastRecord.MallID && e.Module == Enum.LD.SyncModule.EmployeeData, lastRecord, true);
            }).Start();
        }

        /// <summary>
        /// 岗位同步
        /// </summary>
        /// <returns></returns>
        public async Task SyncPosition()
        {
            // 集团ID
            var groupId = RelatedGroupID;
            // 最后一次更新时间
            var isFirstSync = false;
            var lastRecord = await syncRecordRepository.GetAsync(e => e.MallID == groupId && e.Module == Enum.LD.SyncModule.PositionData);
            if (lastRecord == null)
            {
                isFirstSync = true;
                lastRecord = new SyncRecord
                {
                    MallID = groupId,
                    Module = Enum.LD.SyncModule.PositionData,
                    LastSyncTime = DateTime.Now
                };
            }

            // 异步更新
            new Task(async () =>
            {
                var pageIndex = 1;
                var endTime = lastRecord.LastSyncTime;
                if (endTime < DateTime.Now)
                    endTime = DateTime.Now;
                var isover = false;
                List<string> orgs = new List<string>();
                do
                {
                    var orgsRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 11756,
                        Method = "sso_QueryPositions",
                        Args = new List<string> { isFirstSync ? "" : lastRecord.LastSyncTime.ToString("yyyy-MM-dd HH:mm:ss"), pageIndex.ToString(), "20" }
                    })).ConfigureAwait(false);
                    if (orgsRes.Code == -1 || orgsRes.Data == null)
                    {
                        isover = true;
                        break;
                    }
                    orgsRes.Data = orgsRes.Data.Trim('"');
                    var ssoOrgs = orgsRes.Data.ToObject<List<WeaverSSOResult<HPSPositionModel>>>();
                    if (ssoOrgs == null || ssoOrgs.Count == 0)
                    {
                        isover = true;
                        break;
                    }
                    if (orgs.Count == 0)
                        orgs = (await wyOrganizationRepo.GetListAsync(e => e.RelatedID == groupId)).Select(e => e.OrgID).ToList();
                    try
                        {
                            pageIndex++;
                            foreach (var positionITM in ssoOrgs)
                            {
                                var position = positionITM.mainTable;
                                // 只保留中南置地
                                if (orgs.Contains(position.deptid))
                                {
                                    var status = position.eff_STATUS == "A" ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed;
                                    var wyposition = await wyPositionRepo.GetAsync(e => e.RelatedID == groupId && e.PositionID == position.position_NBR);
                                    if (wyposition == null)
                                    {
                                        wyposition = new WYPosition
                                        {
                                            IsDel = false,
                                            CreateTime = DateTime.Now,
                                            CreatorID = 0,
                                            Creator = "自动同步",
                                            OrgID = position.deptid,
                                            PositionID = position.position_NBR,
                                            PositionCode = position.position_NBR,
                                            PositionName = position.descr,
                                            LastUpdateTime = position.lastupddttm,
                                            SuperiorHid = "",
                                            Status = status,
                                            OldOrgID = "",
                                            UpdateTime = DateTime.Now,
                                            Updator = "",
                                            RelatedID = groupId
                                        };
                                        await wyPositionRepo.InsertAsync(wyposition);
                                    }
                                    else if (wyposition.LastUpdateTime <= position.lastupddttm)
                                    {
                                        wyposition.OrgID = position.deptid;
                                        wyposition.PositionID = position.position_NBR;
                                        wyposition.PositionCode = position.position_NBR;
                                        wyposition.PositionName = position.descr;
                                        wyposition.LastUpdateTime = position.lastupddttm;
                                        wyposition.UpdateTime = DateTime.Now;
                                        wyposition.Status = status;
                                        wyposition.Updator = "自动同步更新";
                                        //更新岗位元数据
                                        await wyPositionRepo.UpdateOneAsync(x => x.ID == wyposition.ID, wyposition, true);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                            {
                                CreateTime = DateTime.Now,
                                Exception = ex.ToString(),
                                Type = Enum.Logs.BusinessLogType.BusinessLog,
                                TypeName = Enum.Logs.BusinessLogType.BusinessLog.GetDesc()
                            });
                        }
                }
                while (!isover);
                lastRecord.LastSyncTime = endTime;
                await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == lastRecord.MallID && e.Module == Enum.LD.SyncModule.PositionData, lastRecord, true);
            }).Start();
        }

        /// <summary>
        /// 人员关系同步
        /// </summary>
        /// <returns></returns>
        public async Task SyncEmployeeRelationShip()
        {
            // 集团ID
            var groupId = RelatedGroupID;
            // 最后一次更新时间
            var isFirstSync = false;
            var lastRecord = await syncRecordRepository.GetAsync(e => e.MallID == groupId && e.Module == Enum.LD.SyncModule.EmployeeRelationShipData);
            if (lastRecord == null)
            {
                isFirstSync = true;
                lastRecord = new SyncRecord
                {
                    MallID = groupId,
                    Module = Enum.LD.SyncModule.EmployeeRelationShipData,
                    LastSyncTime = DateTime.Now
                };
            }
            
            await wyEmployeeRelationShip.DeleteManyAsync(e => e.RelatedID == groupId);
            
            // 异步更新
            new Task(async () =>
            {
                var pageIndex = 1;
                var endTime = lastRecord.LastSyncTime;
                if (endTime < DateTime.Now)
                    endTime = DateTime.Now;
                var isover = false;
                var  orgs = (await wyOrganizationRepo.GetListAsync(e => e.RelatedID == groupId)).Select(e => e.OrgID).ToList();
                do
                {
                    var orgsRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 11756,
                        Method = "sso_QueryEmployeeRelationShips",
                        Args = new List<string> { isFirstSync ? "" : lastRecord.LastSyncTime.ToString("yyyy-MM-dd HH:mm:ss"), pageIndex.ToString(), "20" }
                    })).ConfigureAwait(false);
                    if (orgsRes.Code == -1 || orgsRes.Data == null)
                    {
                        isover = true;
                        break;
                    }
                    orgsRes.Data = orgsRes.Data.Trim('"');
                    var ssoOrgs = orgsRes.Data.ToObject<List<WeaverSSOResult<HPSEmployeeRelationShipModel>>>();
                    if (ssoOrgs == null || ssoOrgs.Count == 0)
                    {
                        isover = true;
                        break;
                    }
                    
                    pageIndex++;
                    try
                    {
                        foreach (var relationTP in ssoOrgs)
                        {
                            var relation = relationTP.mainTable;
                            // 只保留中南置地
                            if (orgs.Contains(relation.deptid))
                            {
                                var employee = await wyEmployeeRepo.GetAsync(e => e.RelatedID == groupId 
                                    && e.EmployeeID == relation.emplid && e.PositionID == relation.position_NBR 
                                    && e.OrgID == relation.deptid);
                                var positon = await wyPositionRepo.GetAsync(e => e.RelatedID == groupId 
                                    && e.OrgID == relation.deptid && e.PositionID == relation.position_NBR);
                                if (positon == null)
                                    continue;
                                var status = relation.hr_STATUS == "A" ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed;
                                if (employee == null)// 不同岗位
                                {
                                    employee = await wyEmployeeRepo.GetAsync(e=> e.RelatedID == groupId && e.EmployeeID == relation.emplid);
                                    if (employee == null)
                                        continue;
                                    // 不同岗位
                                    employee.ID = 0;
                                    employee.Status = status;
                                    employee.PositionID = relation.position_NBR;
                                    employee.PositionName = positon?.PositionName;
                                    employee.CreateTime = DateTime.Now;
                                    employee.UpdateTime = DateTime.Now;
                                    employee.OrgID = relation.deptid;
                                    await wyEmployeeRepo.InsertAsync(employee);
                                }
                                else
                                {
                                    employee.PositionID = relation.position_NBR;
                                    employee.PositionName = positon?.PositionName;
                                    employee.OrgID = positon.OrgID;
                                    employee.Status = status;
                                    employee.UpdateTime = DateTime.Now;
                                    await wyEmployeeRepo.UpdateOneAsync(x => x.ID == employee.ID, employee);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.ToString(),
                            Type = Enum.Logs.BusinessLogType.BusinessLog,
                            TypeName = Enum.Logs.BusinessLogType.BusinessLog.GetDesc()
                        });
                    }
                }
                while (!isover);
                lastRecord.LastSyncTime = endTime;
                await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == lastRecord.MallID && e.Module == Enum.LD.SyncModule.EmployeeRelationShipData, lastRecord, true);
            }).Start();
        }

        public async Task InitRelationShipTime()
        {
            var syncRecords = await syncRecordRepository.GetListAsync(e => e.MallID == RelatedGroupID);
            foreach (var syncRecord in syncRecords)
            {
                syncRecord.LastSyncTime = new DateTime(2023, 1, 1);
                await syncRecordRepository.FindOneAndUpdateAsync(e => e.ID == syncRecord.ID, syncRecord);
            }
        }

        #endregion

    }

    /// <summary>
    /// 
    /// </summary>
    public class ShopConfig
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long PrivateMallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> ItemNames { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string BeginTime { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ProjectConfig
    {
        ProjectConfig()
        {
            MallID = 0;
            PrivateMallID = 0;
        }
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long PrivateMallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Telphone { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string BeginTime { get; set; }
    }


    #region SSO model

    public class SSOResult<T> where T : class
    {
        /// <summary>
        /// 状态码
        /// </summary>
        public int code { get; set; }

        public List<T> datalist { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int total_page { get; set; }
    }

    public class WeaverSSOResult<T> where T : class
    {
        public T mainTable { get; set; }
    }

    public class HPSOrganizationModel
    {
        /// <summary>
        /// 上级部门ID
        /// </summary>
        public string part_DEPTID_CHN { get; set; }
        public string manager_POSN { get; set; }
        public string hps_DEPT_CODE { get; set; }
        public string hps_DEPT_RESERVE_1 { get; set; }
        /// <summary>
        /// 部门ID
        /// </summary>
        public string deptid { get; set; }

        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        public DateTime lastupddttm { get; set; }
        /// <summary>
        /// 状态 A/I
        /// </summary>
        public string eff_STATUS { get; set; }
        /// <summary>
        /// 部门类别编码
        /// </summary>
        public string hps_DEPT_TYPE { get; set; }
        /// <summary>
        /// 部门描述
        /// </summary>
        public string descr { get; set; }
        /// <summary>
        /// 部门全称
        /// </summary>
        public string descr254 { get; set; }
        /// <summary>
        /// 部门类别描述
        /// </summary>
        public string descr1 { get; set; }
        public string hps_ORGRJ_CODE { get; set; }
        public string descr2 { get; set; }
    }

    public class HPSEmployeeModel
    {
        /// <summary>
        /// 登录账号
        /// </summary>
        public string hps_RESERVE { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string sex { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string eff_STATUS { get; set; }
        /// <summary>
        /// 员工工号
        /// </summary>
        public string hps_EMPL_CODE { get; set; }
        /// <summary>
        /// 账户状态描述
        /// </summary>
        public string descr6 { get; set; }
        /// <summary>
        /// 账户类型
        /// </summary>
        public string account_TYPE_PYE { get; set; }
        /// <summary>
        /// 账户类型描述
        /// </summary>
        public string descr7 { get; set; }
        /// <summary>
        /// 性别描述
        /// </summary>
        public string descr { get; set; }

        /// <summary>
        /// 人员ID
        /// </summary>
        public string emplid { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 移动电话
        /// </summary>
        public string phone1 { get; set; }

        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        public DateTime lastupddttm { get; set; }
    }

    public class HPSPositionModel
    {
        /// <summary>
        /// 状态 A/I
        /// </summary>
        public string eff_STATUS { get; set; }
        /// <summary>
        /// 职位描述
        /// </summary>
        public string descr { get; set; }
        /// <summary>
        /// 职位ID
        /// </summary>
        public string position_NBR { get; set; }
        /// <summary>
        /// 所属部门ID
        /// </summary>
        public string deptid { get; set; }

        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        public DateTime lastupddttm { get; set; }
    }

    public class HPSEmployeeRelationShipModel
    {
        /// <summary>
        /// 部门ID
        /// </summary>
        public string deptid { get; set; }
        /// <summary>
        /// 岗位ID
        /// </summary>
        public string position_NBR { get; set; }
        /// <summary>
        /// 员工ID
        /// </summary>
        public string emplid { get; set; }

        /// <summary>
        /// 值列表为I/A，A代表员工当前在职，I代表员工当前离职
        /// </summary>
        public string hr_STATUS { get; set; }
    }


    public class MerchantResult<T>
    {
        public bool success { get; set; }
        public string message { get; set; }
        public int code { get; set; }
        public T result { get; set; }
    }

    public class SSOUserModel
    {
        public Merchant merchant { get; set; }
    }

    public class Merchant
    {
        /// <summary>
        /// 用户登录名
        /// </summary>
        public string userName { get; set; }
        public string name { get; set; }
        public string hpsOrgCode { get; set; }
        public int category { get; set; }
        public string id { get; set; }
    }

    #endregion
}
