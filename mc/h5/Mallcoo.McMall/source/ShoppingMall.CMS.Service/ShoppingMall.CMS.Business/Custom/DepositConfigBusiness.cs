using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 商品定制活动相关
    /// </summary>
    public class DepositConfigBusiness
    {
        #region GetInstance

        private static Lazy<DepositConfigBusiness> _instance = new Lazy<DepositConfigBusiness>(() => new DepositConfigBusiness());
        public static DepositConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo

        /// <summary>
        /// 寄存配置
        /// </summary>
        DepositConfigRepository depositConfigRep => RepositoryContainer.Resolve<DepositConfigRepository>();

        #endregion

        #region 寄存配置

        /// <summary>
        /// 寄存配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetDepositConfigListResponse> DepositConfigGetList(GetDepositConfigListRequest request)
        {
            var result = new Result<GetDepositConfigListResponse>();
            GetDepositConfigListResponse response = new GetDepositConfigListResponse();
            try
            {
                List<DepositConfig> list = depositConfigRep.GetList(request.MallID, request.ShopID, request.PageIndex, request.PageSize);

                if (list == null || list.Count == 0)
                {
                    result.Data = response;
                    return result;
                }
                var totalCount = depositConfigRep.GetCount(request.MallID, request.ShopID);
                var shopIds = list.Select(A => new GetBatchShopsReqModel
                {
                    MallID = request.MallID,
                    shopIds = list.Select(x => x.ShopID).Distinct().ToList()
                }).Distinct().ToList();

                var shops = MallShopBusiness.GetInstance.GetShopByDb(shopIds);
                List<DepositConfigListViewDto> viewDtos = new List<DepositConfigListViewDto>();
                foreach (var config in list)
                {
                    DepositConfigListViewDto viewDto = new DepositConfigListViewDto();
                    viewDto.ID = config.ID;

                    var shop = shops.Where(x => x.ShopID == config.ShopID).FirstOrDefault();
                    viewDto.ShopName = shop != null ? shop.ShopName : config.ShopID.ToString();
                    viewDto.EffectTime = config.EffectTime;

                    string overTimeDesc = string.Format("超时{0}个{1}收取服务费，超时{2}{3}收归平台", config.BillTime, config.BillType.GetDescription(), config.RecycleTime, config.RecycleType.GetDescription());
                    viewDto.OverTimeDesc = overTimeDesc;

                    var itemNames = config.Items.Select(x => x.Name).ToList();
                    string depositDesc = string.Join(";", itemNames);
                    viewDto.DepositDesc = depositDesc;
                    viewDto.UpdateTime = config.UpdateTime;
                    viewDto.Updator = config.Updator;
                    viewDto.ExpressWay = config.ExpressWay;
                    viewDtos.Add(viewDto);
                }
                response.DepositConfigDtos = viewDtos;
                response.TotalCount = totalCount;
                result.Data = response;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }


            return result;
        }


        /// <summary>
        /// 获取单个寄存配置，用户编辑、查看等
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<DepositConfigDto> DepositConfigGetOne(GetDepositConfigRequest request)
        {
            var result = new Result<DepositConfigDto>();

            try
            {
                var entity = depositConfigRep.Get(x => x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }

                var data = ModelConverter.ConvertObject<DepositConfig, DepositConfigDto>(entity);

                result.Data = data;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 保存寄存配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result DepositConfigSave(SaveDepositConfigRequest request, CMSUserSModel user)
        {
            var result = new Result();

            //更新
            foreach (var configItem in request.Items)
            {
                if (configItem.Type == 0) { configItem.Type = DepositTypeEnum.General; }
                if (string.IsNullOrEmpty(configItem.UniqueID))
                {
                    configItem.UniqueID = Guid.NewGuid().ToString("N");
                }
            }

            var entity = depositConfigRep.Get(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                entity = new DepositConfig();
                entity.MallID = request.MallID;
                entity.ShopID = request.ShopID;
                entity.EffectTime = request.EffectTime;
                entity.BillTime = request.BillTime;
                entity.BillType = request.BillType;
                entity.RecycleTime = request.RecycleTime;
                entity.RecycleType = request.RecycleType;
                entity.RenewTime = request.RenewTime;
                entity.RenewType = request.RenewType;
                entity.Desc = request.Desc;
                entity.Items = request.Items;
                entity.Status = Mallcoo.Lib.Enum.Status.Normal;

                entity.CreateTime = DateTime.Now;
                entity.Creator = user.Name;
                entity.CreatorID = user.ID;
                entity.UpdateTime = DateTime.Now;
                entity.Updator = user.Name;
                entity.UpdatorID = user.ID;
                entity.ExpressWay = ExpressWayEnum.SF;

                //插入数据
                depositConfigRep.InsertOne(entity);
            }
            else
            {

                UpdateDepositConfig(request, entity, user);
            }

            return result;
        }

        /// <summary>
        /// 更新寄存配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        private void UpdateDepositConfig(SaveDepositConfigRequest request, DepositConfig entity, CMSUserSModel user)
        {
            foreach (var item in entity.Items)
            {
                var it=request.Items.FirstOrDefault(x => x.UniqueID == item.UniqueID);
                if (it != null) {
                    item.ShelfGridQuantity = it.ShelfGridQuantity;
                    item.ShelfQuantity = it.ShelfQuantity;
                }
            }
            depositConfigRep.FindOneAndUpdate(x => x.ID == request.ID,
                u => u.Set(x => x.EffectTime, request.EffectTime)
                .Set(x => x.BillTime, request.BillTime).Set(x => x.BillType, request.BillType)
                .Set(x => x.RecycleTime, request.RecycleTime).Set(x => x.RecycleType, request.RecycleType)
                .Set(x => x.RenewTime, request.RenewTime) .Set(x => x.RenewType, request.RenewType)
                .Set(x => x.Desc, request.Desc).Set(x => x.Items, request.Items)
                .Set(x => x.UpdateTime, DateTime.Now) .Set(x => x.Updator, user.Name).Set(x => x.UpdatorID, user.UpdatorID)
                );
        }

        #endregion

        /// <summary>
        /// 寄存方式设置厂长推荐
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <param name="isRecommend"></param>
        /// <returns></returns>
        public Result Recommend(DepositRecommendRequest request, CMSUserSModel currentCMSUser, bool isRecommend)
        {
            var result = new Result();
            var config = depositConfigRep.Get(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            if (config == null) {
                result.SetError("参数错误");
                return result;
            }
            var configItem = config.Items.FirstOrDefault(x => x.UniqueID == request.UniqueID);
            if (configItem == null)
            {
                result.SetError("参数错误");
                return result;
            }
            configItem.Type = isRecommend? DepositTypeEnum.PlantRecommend:DepositTypeEnum.General;
            depositConfigRep.UpdateOne(x => x.ID == config.ID, x => x.Set(t => t.Items, config.Items)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t=>t.Updator,currentCMSUser.NickName).Set(t=>t.UpdatorID,currentCMSUser.ID));
            return result;
        }

        /// <summary>
        /// 保存快递方式
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expressWay"></param>
        /// <returns></returns>
        public Result SaveExpressWay(long id, ExpressWayEnum expressWay) {
            var result = new Result();
            if (id <= 0 || expressWay == 0) {
                result.SetError("参数错误");
                return result;
            }

            depositConfigRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExpressWay, expressWay));
            return result;
        }
    }
}
