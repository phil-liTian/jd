using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BI;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.BI
{
    public class BISyncCommercialTypeBusiness
    {
        const string ExConfig_BICommercialTypeSync_McOpen10App = "BICommercialTypeSync_McOpen10App";
        Entity.OpenPlatform.AppSetting McOpen10App = null;

        private async Task<Entity.OpenPlatform.AppSetting> GetMcOpenApp(long mallId)
        {
            if (McOpen10App == null)
            {
#if DEBUG
                McOpen10App = new Entity.OpenPlatform.AppSetting
                {
                    AppId = "58b4eb293ae74f21ac07db5d",
                    PublicKey = "1fea74bd0b70062c",
                    PrivateKey = "3844a3f95aabad6c",
                };
                return McOpen10App;
#endif
                var res = await MallExtentionConfigBusiness.GetMallExtentionConfigMcOpen10AppSetting(mallId, ExConfig_BICommercialTypeSync_McOpen10App);
                if (res.Item1)
                {
                    McOpen10App = res.Item2;
                }
                else
                {
                    throw new Exception("未正确配置此功能");
                }
            }
            return McOpen10App;
        }

        Lazy<MLong_CustomRepostory<BISyncCommercialType>> BISyncCommercialTypeRepository = new Lazy<MLong_CustomRepostory<BISyncCommercialType>>(() =>
        {
            return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<BISyncCommercialType>>();
        });

        public async Task AddAsync(long mallId, List<long> shopIds, long cmsUserId, string cmsUserName)
        {
            var allBISyncShopIds = await GetAllBISyncShopIds(mallId);
            shopIds.RemoveAll(o => allBISyncShopIds.Contains(o));
            foreach (var shopId in shopIds)
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                {
                    MallID = mallId,
                    ShopID = shopId,
                    IsIgoredStatus = true,
                });
                if (shopRes.Code == 1)
                {
                    await AddAsync(new BISyncCommercialType()
                    {
                        MallID = mallId,
                        ShopId = shopRes.Data.ShopID,
                        ShopCode = shopRes.Data.ShopCode,
                        ShopName = shopRes.Data.ShopName,
                        FloorPlan = $"{shopRes.Data.FloorName},{shopRes.Data.DoorNo}",
                        CommercialType = shopRes.Data.CommercialTypeName,
                        SubCommercialType = shopRes.Data.SubCommercialTypeName,
                        ShopStatus = (int)shopRes.Data.Status,
                        SyncStatus = 0,

                        BIShopName = shopRes.Data.ShopName,

                        CreatorID = cmsUserId,
                        Creator = cmsUserName,
                    });
                }
            };
            //var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListByIDsAsync(new Mall.Service.ContractModel.GetShopListByIDsRequest()
            //{
            //    MallID = mallId,
            //    shopIds = shopids,
            //});
            //if (shopRes.Code == 1)
            //{
            //    foreach (var item in shopRes.Data.ShopList)
            //    {
            //        await AddAsync(new BISyncCommercialType()
            //        {
            //            MallID = mallId,
            //            ShopId = item.ShopID,
            //            ShopName = item.Name,
            //            FloorPlan = $"{item.FloorName},{item.DoorNo}"
            //        });
            //    }
            //}
        }

        public async Task<(BISyncCommercialType, bool, string)> UpdateAsync(BISyncCommercialType entity, bool isSync = false)
        {
            //刷新一遍MP商户信息
            var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = entity.MallID,
                ShopID = entity.ShopId,
                IsIgoredStatus = true,
            });
            if (shopRes.Code == 1)
            {
                entity.ShopName = shopRes.Data.ShopName;
                entity.ShopCode = shopRes.Data.ShopCode;
                entity.CommercialType = shopRes.Data.CommercialTypeName;
                entity.SubCommercialType = shopRes.Data.SubCommercialTypeName;
                entity.FloorPlan = $"{shopRes.Data.FloorName},{shopRes.Data.DoorNo}";
                entity.ShopStatus = (int)shopRes.Data.Status;
            }
            Tuple<bool, string> syncRes = new Tuple<bool, string>(false, "");
            if (isSync)
            {
                syncRes = await SyncToBIAsync(entity);
                entity.SyncStatus = syncRes.Item1 ? 1 : 0;
            }
            entity.UpdateTime = entity.CreateTime = DateTime.Now;
            var updater = MLong_CustomRepostory<BISyncCommercialType>.Update
                .Set(o => o.BIShopName, entity.BIShopName)
                .Set(o => o.BICommercialType, entity.BICommercialType)
                .Set(o => o.BISubCommercialType, entity.BISubCommercialType)
                .Set(o => o.BIThirdCommercialType, entity.BIThirdCommercialType)
                .Set(o => o.SyncStatus, entity.SyncStatus)

                .Set(o => o.ShopName, entity.ShopName)
                .Set(o => o.ShopCode, entity.ShopCode)
                .Set(o => o.FloorPlan, entity.FloorPlan)
                .Set(o => o.ShopStatus, entity.ShopStatus)
                .Set(o => o.CommercialType, entity.CommercialType)
                .Set(o => o.SubCommercialType, entity.SubCommercialType)

                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, entity.UpdateTime);
            entity = await BISyncCommercialTypeRepository.Value.FindOneAndUpdateAsync(o => o.MallID == entity.MallID && o.ID == entity.ID, update: updater);
            if (isSync)
            {
                return (entity, syncRes.Item1, syncRes.Item2);
            }
            else
            {
                return (entity, true, "");
            }
        }
        public async Task<BISyncCommercialType> AddAsync(BISyncCommercialType entity, bool isSync = false, bool isGetShopInfo = false)
        {
            if (isGetShopInfo)
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                {
                    MallID = entity.MallID,
                    ShopID = entity.ShopId,
                    IsIgoredStatus = true,
                });
                if (shopRes.Code == 1)
                {
                    entity.ShopName = shopRes.Data.ShopName;
                    entity.ShopCode = shopRes.Data.ShopCode;
                    entity.CommercialType = shopRes.Data.CommercialTypeName;
                    entity.SubCommercialType = shopRes.Data.SubCommercialTypeName;
                    entity.FloorPlan = $"{shopRes.Data.FloorName},{shopRes.Data.DoorNo}";
                    entity.ShopStatus = (int)shopRes.Data.Status;
                }
            }
            if (isSync)
            {
                entity.SyncStatus = (await SyncToBIAsync(entity)).Item1 ? 1 : 0;
            }

            entity.UpdateTime = entity.CreateTime = DateTime.Now;
            var updater = MLong_CustomRepostory<BISyncCommercialType>.Update
                .Set(o => o.ShopId, entity.ShopId)
                .Set(o => o.ShopName, entity.ShopName)
                .Set(o => o.ShopCode, entity.ShopCode)
                .Set(o => o.ShopStatus, entity.ShopStatus)
                .Set(o => o.CommercialType, entity.CommercialType)
                .Set(o => o.SubCommercialType, entity.SubCommercialType)
                .Set(o => o.BIShopName, entity.BIShopName)
                .Set(o => o.BICommercialType, entity.BICommercialType)
                .Set(o => o.BISubCommercialType, entity.BISubCommercialType)
                .Set(o => o.BIThirdCommercialType, entity.BIThirdCommercialType)
                .Set(o => o.SyncStatus, entity.SyncStatus)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, entity.UpdateTime);
            if (entity.ID == 0)
            {
                updater
                    .Set(o => o.CreateTime, entity.UpdateTime)
                    .Set(o => o.Creator, entity.Creator)
                    .Set(o => o.CreatorID, entity.CreatorID);
            }
            entity.ID = entity.ShopId;
            return await BISyncCommercialTypeRepository.Value.FindOneAndUpdateAsync(o => o.MallID == entity.MallID && o.ID == entity.ID, update: updater, isUpsert: true);

        }

        public async Task<Tuple<List<BISyncCommercialType>, long>> GetPageListAsync(long mallId, int pageIndex, int pageSize, string shopName, long? shopId, int? shopStatus, string mpCommType, string mpSubCommType, int? syncStatus, string biShopName, string biCommType, string biSubCommType, string biThirdCommType)
        {
            var filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.MallID, mallId);
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Where(o => o.ShopName.ToLower().Contains(shopName.ToLower())));
            }
            if (shopId.HasValue)
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.ShopId, shopId.Value));
            }
            if (shopStatus.HasValue)
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.ShopStatus, shopStatus.Value));
            }
            if (!string.IsNullOrWhiteSpace(mpCommType))
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.CommercialType, mpCommType));
            }
            if (!string.IsNullOrWhiteSpace(mpSubCommType))
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.SubCommercialType, mpSubCommType));
            }

            if (!string.IsNullOrWhiteSpace(biShopName))
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Where(o => o.BIShopName.ToLower().Contains(biShopName.ToLower())));
            }
            if (syncStatus.HasValue)
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.SyncStatus, syncStatus.Value));
            }

            if (!string.IsNullOrWhiteSpace(biCommType))
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.BICommercialType, biCommType));
            }
            if (!string.IsNullOrWhiteSpace(biSubCommType))
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.BISubCommercialType, biSubCommType));
            }
            if (!string.IsNullOrWhiteSpace(biThirdCommType))
            {
                filter = MLong_CustomRepostory<BISyncCommercialType>.Filter.And(filter, MLong_CustomRepostory<BISyncCommercialType>.Filter.Eq(o => o.BIThirdCommercialType, biThirdCommType));
            }
            return await BISyncCommercialTypeRepository.Value.TupleList(filter, pageIndex: pageIndex, pageSize: pageSize);
        }

        public async Task<List<BISyncCommercialType>> GetPageListAsync(long mallId)
        {
            return await BISyncCommercialTypeRepository.Value.GetListAsync(o => o.MallID == mallId);
        }

        public async Task<Tuple<bool, string>> SyncToBIAsync(BISyncCommercialType entity)
        {
            if (entity.MallID > 0)
            {
                if (string.IsNullOrWhiteSpace(entity.ShopCode))
                {
                    var _entity = await BISyncCommercialTypeRepository.Value.GetAsync(o => o.MallID == entity.MallID && o.ShopId == entity.ShopId);
                    if (_entity != null)
                    {
                        entity.ShopCode = _entity.ShopCode;
                    }
                }
                var app = await GetMcOpenApp(entity.MallID);
                var biEntity = new
                {
                    unique_id = Custom.Code.EncryptHelper.MD5String(Newtonsoft.Json.JsonConvert.SerializeObject(entity)),
                    shop_code = entity.ShopCode,
                    dev_shop_id = entity.ShopId,
                    shop_name_to_b = entity.BIShopName,
                    commercial_type_to_b = entity.BICommercialType,
                    sub_commercial_type_to_b = entity.BISubCommercialType,
                    third_commercial_type_to_b = entity.BIThirdCommercialType,
                };
                var res = await WeiXin.McOpenApi.GetInstance.BIShopDataImportV1<object>(biEntity, app.AppId, app.PublicKey, app.PrivateKey);
                if (res.Code == 1)
                {
                    return new Tuple<bool, string>(true, "");
                }
                else
                {
                    return new Tuple<bool, string>(false, res.Message);
                }
            }
            return new Tuple<bool, string>(false, "参数错误，缺少MallID");
        }

        public async Task<List<long>> GetAllBISyncShopIds(long mallId)
        {
            var list = await BISyncCommercialTypeRepository.Value.GetListAsync(o => o.MallID == mallId);
            if (list != null)
            {
                return list.Select(o => o.ShopId).ToList();
            }
            return new List<long>();
        }
    }
}
