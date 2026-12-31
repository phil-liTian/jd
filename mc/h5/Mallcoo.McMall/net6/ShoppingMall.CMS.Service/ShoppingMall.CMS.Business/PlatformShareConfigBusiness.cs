using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MPUserIdentity.ContractModel;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 平台佣金配置表 业务逻辑
    /// </summary>
    public class PlatformShareConfigBusiness
    {
        #region GetInstance
        private static Lazy<PlatformShareConfigBusiness> _lazy = new Lazy<PlatformShareConfigBusiness>(() => { return new PlatformShareConfigBusiness(); });
        public static PlatformShareConfigBusiness GetInstance => _lazy.Value;
        private PlatformShareConfigBusiness() { }
        #endregion

        #region 仓储
        /// <summary>
        /// 平台佣金配置 仓储
        /// </summary>
        private PlatformBrokerageConfigRepository PlatformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 商场配置 仓储
        /// </summary>
        private MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        #endregion

        public Result<PlatformBrokerageConfigModel> GetList(PlatformBrokerageConfigSearch request)
        {
            Result<PlatformBrokerageConfigModel> result = new Result<PlatformBrokerageConfigModel>();

            #region 基础参数校验
            if (request == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            List<long> shopIDs = new List<long>();
            if (request.ShopID.HasValue)
            {
                shopIDs.Add(request.ShopID.Value);
            }
            else if (!string.IsNullOrWhiteSpace(request.ShopName))
            {
                var shopList = MallShopBusiness.GetInstance.GetShopListByName(request.ShopName);
                if (shopList != null && shopList.Count > 0)
                {
                    shopIDs.AddRange(shopList.Select(t => t.ShopID).ToList());
                }
                else
                {
                    //按商户名称没查到商户，则插入一个不存在的商户ID
                    shopIDs.Add(0);
                }
            }

            result.Data = new PlatformBrokerageConfigModel();

            long count = 0;
            List<PlatformBrokerageConfig> configList = PlatformBrokerageConfigRep.GetListByMallID(out count, request.GroupID, request.MallID, request.MallName, shopIDs, request.ProductChannelID, request.PageIndex, request.PageSize);
            result.Data.Count = count;

            #region 拼接结果集
            var channels = ProductChannelBusiness.GetInstance.GetListByIds(configList.Select(t => t.ProductChannelID).ToList());

            result.Data.ConfigList = new List<PlatformBrokerageConfigListModel>();

            //如果是集团层来获取数据，则需要从MallConfig中获取一些商场对应的配置数据
            List<MallConfig> mallConfigList = new List<MallConfig>();
            if (request.GroupID > 0 && configList.Count > 0)
            {
                var mallIDs = configList.Select(x => x.MallID);
                mallConfigList = mallConfigRep.GetBaseListByMallIds(mallIDs);
            }

            foreach (var config in configList)
            {
                PlatformBrokerageConfigListModel model = ModelConverter.ConvertObject<PlatformBrokerageConfig, PlatformBrokerageConfigListModel>(config);

                var shops = MallShopBusiness.GetInstance.GetShopByIDsV2(config.MallID, config.ShopIDList);
                model.ShopNameList = shops.Data == null ? new List<string>() : shops.Data.Select(t => t.Name).ToList();

                model.ProductChannelName = channels.FirstOrDefault(t => t.ID == config.ProductChannelID)?.Name;
                result.Data.ConfigList.Add(model);

                #region 商场配置MallConfig
                MallConfig mallConfig = mallConfigList.FirstOrDefault(x => x.MallID == config.MallID);
                if (mallConfig != null)
                {
                    model.MallBrokerageMerchant = mallConfig.MallBrokerageMerchant;
                    model.MallBrokerageMerchantName = mallConfig.MallBrokerageMerchantName;
                }
                #endregion
            }

            #endregion

            return result;
        }

        /// <summary>
        /// 查询不需要显示的商户集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<List<long>> GetNotShopIdList(long mallID, long? id = null)
        {
            Result<List<long>> result = new Result<List<long>>();

            //获取所有商户
            var allShops = MallShopBusiness.GetInstance.GetShops(mallID);
            var allShopIds = allShops.Data.Select(t => t.ID).ToList();

            //获取电商商户
            var usedShops = MallShopBusiness.GetInstance.GetShopByMallID(mallID);
            var usedShopIds = usedShops.Select(t => t.ShopID).ToList();

            //返回不属于电商商户的ID集合
            var notShopIds = allShopIds.Where(shopId => !usedShopIds.Contains(shopId)).ToList();

            //追加已经配置过的商户
            var existedShopIds = PlatformBrokerageConfigRep.GetShopIdListByMallID(mallID, id);
            notShopIds.AddRange(existedShopIds);

            result.Data = notShopIds;

            return result;
        }

        /// <summary>
        /// 编辑平台分账商场配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result UpdateConfig(UpdatePSConfigModel model)
        {
            Result result = new Result();

            if (model == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }

            ProductChannel channel;
            using (UnitOfWork work = new UnitOfWork())
            {
                channel = work.ProductChannelRep.GetByID(model.ProductChannelID);
            }
            if (channel.SourceType != ProductSource3TP.JDVOP && model.AccountType == PayAccountType.Platform && model.MchID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "配置平台收款账户ID";
                return result;
            }
            if (channel.SourceType != ProductSource3TP.JDVOP && model.AccountType == PayAccountType.SingleShop && (model.ShopIDList == null || model.ShopIDList.Count == 0))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择收款账号";
                return result;
            }
            //产品要求 双向校验，如遇并发问题，产品承担 22041225
            if (model.GroupID > 0 && model.BrokerageScale > 0)
            {
                var mallConfig = mallConfigRep.Get(x => x.MallID == model.MallID, readPreference: ReadPreference.PrimaryPreferred) ?? new MallConfig();
                if (mallConfig.IsUseGroup && string.IsNullOrWhiteSpace(mallConfig.MallBrokerageMerchant))
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "当前商场未配置抽佣账户，请先配置";
                    return result;
                }
            }

            var isExist= PlatformBrokerageConfigRep.Exists(x => x.MallID == model.MallID && x.ProductChannelID == model.ProductChannelID && x.ID != model.ID);
            if (isExist) {
                result.Code = CodeEnum.ParamError;
                result.Message = "当前商场配置已存在";
                return result; 
            }
            if (model.ID == 0)
            {
                // 新增
                var entity = new PlatformBrokerageConfig();
                entity.GroupID = model.GroupID;
                entity.MallID = model.MallID;
                entity.MallName = model.MallName;
                entity.ShopIDList = model.ShopIDList;
                entity.ProductChannelID = model.ProductChannelID;
                entity.BrokerageScale = model.BrokerageScale;
                entity.AccountType = model.AccountType;
                entity.MchID = model.MchID;
                entity.MchName = model.MchName;
                entity.OpenBudgetControl = model.OpenBudgetControl;
                entity.Status = Status.Normal;
                entity.CreateTime = model.UpdaterTime;
                entity.Creator = model.Updater;
                entity.CreatorID = model.UpdaterID;
                entity.UpdateTime = model.UpdaterTime;
                entity.Updator = model.Updater;
                entity.UpdatorID = model.UpdaterID;
                PlatformBrokerageConfigRep.Insert(entity);

                if (model.GroupID > 0)
                {
                    //同步渠道商品
                    PCLSyncBusiness.GetInstance.ConductMallForGroup(this.mallConfigRep.Get(r => r.MallID == model.MallID), model.ProductChannelID, model.UpdaterID, model.Updater);
                }
            }
            else
            {
                bool needSync = false;
                //如果是集团侧需要同步
                if (model.GroupID > 0)
                {
                    var config = PlatformBrokerageConfigRep.Get(x => x.ID == model.ID);
                    if (config.ProductChannelID != model.ProductChannelID)
                    {
                        needSync = true;
                    }

                }
                // 编辑
                PlatformBrokerageConfigRep.UpdateOne(t => t.ID == model.ID, x => x
                .Set(t => t.GroupID, model.GroupID)
                .Set(t => t.MallID, model.MallID)
                .Set(t => t.MallName, model.MallName)
                .Set(t => t.ShopIDList, model.ShopIDList)
                .Set(t => t.ProductChannelID, model.ProductChannelID)
                .Set(t => t.BrokerageScale, model.BrokerageScale)
                .Set(t => t.AccountType, model.AccountType)
                .Set(t => t.MchID, model.MchID)
                .Set(t => t.MchName, model.MchName)
                .Set(t => t.OpenBudgetControl, model.OpenBudgetControl)
                .Set(t => t.UpdateTime, model.UpdaterTime)
                .Set(t => t.Updator, model.Updater)
                .Set(t => t.UpdatorID, model.UpdaterID)
                );
                if (needSync)
                {
                    //同步渠道商品
                    PCLSyncBusiness.GetInstance.ConductMallForGroup(this.mallConfigRep.Get(r => r.MallID == model.MallID), model.ProductChannelID, model.UpdaterID, model.Updater);
                }
            }

            //目前只有京东国际需要此逻辑，后续有其它第三方渠道也可以加上
            if (channel.SourceType == ProductSource3TP.JDInternational)
            {
                //变更对应的商户第三方类别
                ShopShowConfigBusiness.GetInstance.UpdateShopSource(model.MallID, model.ShopIDList, channel.SourceType, model.UpdaterID, model.Updater);
            }

            return result;
        }


        #region 根据指定商场和渠道集合，获取其对应的商户ID集合
        /// <summary>
        /// 根据指定商场和渠道集合，获取其对应的商户ID集合
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public Result<List<PlatformBrokerageConfigListModel>> GetShopIDsByMallAndChannel(GetShopIDsByMallAndChannelRequest request)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || request.ChannelIDs == null || request.ChannelIDs.Count == 0)
            {
                return new Result<List<PlatformBrokerageConfigListModel>>() { Code = CodeEnum.ParamError, Message = CodeEnum.ParamError.GetDescription() };
            }

            //获取其对应的配置
            List<PlatformBrokerageConfig> configList = PlatformBrokerageConfigRep.GetListByMallAndChannels(request.MallID, request.ChannelIDs);

            Result<List<PlatformBrokerageConfigListModel>> result = new Result<List<PlatformBrokerageConfigListModel>>();
            result.Data = ModelConverter.ConvertObject<List<PlatformBrokerageConfig>, List<PlatformBrokerageConfigListModel>>(configList);
            return result;
        }
        #endregion

        #region 刷数据
        public void UpdatePlatformBrokerageConfig(long id, long mallId)
        {
            PlatformBrokerageConfigRep.UpdateOne(x => x.ID == id && x.MallID == mallId, x => x.Set(t => t.AccountType, PayAccountType.SingleShop));
        }


        #endregion


        /// <summary>
        /// 更新数据状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="enable"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public async Task<Result> ChangeStatusForGroup(ChangeStatusForGroupRequest request, bool enable, CMSUserSModel currentCMSUser)
        {
            Status status = Status.Normal;
            if (!enable)
            {
                status = Status.Freezed;
            }
            var entity =await PlatformBrokerageConfigRep.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.ProductChannelID == request.ChannelID && x.GroupID == request.GroupID && x.Status != Status.Deleted
            , x => x.Set(t => t.Status, status).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.NickName).Set(t => t.UpdatorID, currentCMSUser.ID));

            if (entity == null) {
                return Result.Error(CodeEnum.DataError, "更新失败，请检查");
            }
            return Result.Success();
        }
    }
}
