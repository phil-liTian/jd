
using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ShopBaseConfigBusiness
    {
        #region GetInstance
        private static Lazy<ShopBaseConfigBusiness> _lazy = new Lazy<ShopBaseConfigBusiness>(() => { return new ShopBaseConfigBusiness(); });
        public static ShopBaseConfigBusiness GetInstance => _lazy.Value;
        private ShopBaseConfigBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 商户基础配置 仓储
        /// </summary>
        private ShopBaseConfigRepository ShopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigRepository>();

        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        #endregion

        /// <summary>
        /// 获取商户基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public ShopBaseConfig Get(long mallID, long shopID, long groupID = 0)
        {
            if (groupID > 0)
            {
                return ShopBaseConfigRep.Get(o => o.GroupID == groupID);
            }
            return ShopBaseConfigRep.Get(o => o.MallID == mallID && o.ShopID == shopID);
        }

        /// <summary>
        /// 新增或者修改商户基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result AddOrUpdate(ShopConfigSaveModel request)
        {
            ShopBaseConfig info = null;
            bool isGroup = false;
            if (request.GroupID > 0)
            {
                isGroup = true;
                info = ShopBaseConfigRep.Get(x => x.GroupID == request.GroupID, readPreference: ReadPreference.PrimaryPreferred);
            }
            else
            {
                info = ShopBaseConfigRep.Get(o => o.MallID == request.MallID && o.ShopID == request.ShopID);
            }
            Result result = CheckData(request, info);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }
            #region 拼接配置实体
            //没有开启备货 IsOpenRefund 字段一定为false
            if (!request.IsOpenStockUp)
            {
                request.IsOpenRefund = false;
            }
            if (!request.SupportInvoice)
            {
                request.SupportVATInvoice = false;
                request.InvoiceAfterOrder = false;
                request.SupportCouponInvoice = false;
            }
            ShopBaseConfig shopBaseConfigEntity = ModelConverter.ConvertObject<ShopConfigSaveModel, ShopBaseConfig>(request);
            #endregion
            if (info == null)
            {
                if (isGroup)
                {
                    //生成虚拟商户ID
                    var pclShopConfig = ShopBaseConfigRep.Get(x => x.MallID == 0, sortExp: x => x.ShopID, sortType: MallCoo.Framework.MongoDB.SortType.Descending);
                    shopBaseConfigEntity.ShopID = pclShopConfig.ShopID + 1;
                }
                shopBaseConfigEntity.Creator = shopBaseConfigEntity.Updator;
                shopBaseConfigEntity.CreatorID = shopBaseConfigEntity.UpdatorID;
                ShopBaseConfigRep.Insert(shopBaseConfigEntity);
            }
            else
            {
                ShopBaseConfigRep.UpdateOne(x => x.ID == info.ID,
                    x => x.Set(t => t.IsOpenMgMessage, shopBaseConfigEntity.IsOpenMgMessage)
                    .Set(t => t.IsOpenRefund, shopBaseConfigEntity.IsOpenRefund)
                    .Set(t => t.IsOpenStockUp, shopBaseConfigEntity.IsOpenStockUp)
                    .Set(t => t.MgMessageType, shopBaseConfigEntity.MgMessageType)
                    .Set(t => t.ShopName, shopBaseConfigEntity.ShopName)
                    .Set(t => t.Mobile, shopBaseConfigEntity.Mobile)
                    .Set(t => t.SupportInvoice, shopBaseConfigEntity.SupportInvoice)
                    .Set(t => t.SupportCouponInvoice, shopBaseConfigEntity.SupportCouponInvoice)
                    .Set(t => t.SupportVATInvoice, shopBaseConfigEntity.SupportVATInvoice)
                    .Set(t => t.UserIds, shopBaseConfigEntity.UserIds)
                    .Set(t => t.ThawType, shopBaseConfigEntity.ThawType)
                    .Set(t => t.ThawDelayDays, shopBaseConfigEntity.ThawDelayDays)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, shopBaseConfigEntity.Updator)
                    .Set(t => t.AutoRefund, shopBaseConfigEntity.AutoRefund)
                    .Set(t => t.UpdatorID, shopBaseConfigEntity.UpdatorID)
                    .Set(t => t.OpenShopService, shopBaseConfigEntity.OpenShopService)
                    .Set(t => t.ServiceTel, shopBaseConfigEntity.ServiceTel)
                    .Set(t => t.ServiceTitle, shopBaseConfigEntity.ServiceTitle)
                    .Set(t => t.ServicePhoto, shopBaseConfigEntity.ServicePhoto)
                    .Set(t => t.InvoiceAfterOrder, shopBaseConfigEntity.InvoiceAfterOrder)
                    .Set(t => t.IsRegularOpen, shopBaseConfigEntity.IsRegularOpen)
                    .Set(t => t.RegularType, shopBaseConfigEntity.RegularType)
                    .Set(t => t.RegularBegin, shopBaseConfigEntity.RegularBegin)
                    .Set(t => t.RegularEnd, shopBaseConfigEntity.RegularEnd)
                    //.Set(t => t.TakeOutBegin, shopBaseConfigEntity.TakeOutBegin)
                    //.Set(t => t.TakeOutEnd, shopBaseConfigEntity.TakeOutEnd)
                    //.Set(t => t.TakeOutDesc, shopBaseConfigEntity.TakeOutDesc)
                    //.Set(t => t.ShowTakeOutProduct, shopBaseConfigEntity.ShowTakeOutProduct)
                    );
                if (info.ShopID == BusinessConfig.VirtulShopID && info.ShopName != shopBaseConfigEntity.ShopName)
                {
                    ShopShowConfigBusiness.GetInstance.UpdateMallVirtulShopName(shopBaseConfigEntity.ShopName, request.UpdatorID, request.Updator);
                }
                else if (isGroup && info.ShopName != shopBaseConfigEntity.ShopName)
                {
                    ShopShowConfigBusiness.GetInstance.UpdateMallVirtulShopName(info.ShopID, shopBaseConfigEntity.ShopName, request.UpdatorID, request.Updator);
                }
            }
            return result;
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(ShopConfigSaveModel request, ShopBaseConfig info)
        {
            Result result = new Result();
            #region 基础参数校验
            if (request == null || (request.MallID <= 0 && request.ShopID != BusinessConfig.VirtulShopID && request.GroupID == 0) || (request.ShopID <= 0 && request.GroupID == 0))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            if (request.ThawType == Enum.ThawTypeEnum.OrderComplete && request.ThawDelayDays > 15)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "卡券类商品解冻时效0~15天，请重新添写";
                return result;
            }
            else if (request.ThawType != Enum.ThawTypeEnum.OrderComplete)
            {
                request.ThawDelayDays = 0;
            }
            if (request.OpenShopService && string.IsNullOrWhiteSpace(request.ServiceTel))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请填写客服电话";
                return result;
            }
            #endregion

            if (request.IsRegularOpen && request.RegularType == Enum.RegularTypeEnum.Period)
            {
                if (!request.RegularBegin.HasValue || !request.RegularEnd.HasValue)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "请配置店铺营业时间";
                    return result;
                }
                if (request.RegularBegin.Value >= request.RegularEnd.Value)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "店铺营业时间结束时间需大于开始时间";
                    return result;
                }
            }
            else
            {
                request.RegularBegin = null;
                request.RegularEnd = null;
            }
            if (info != null && (info.TakeOutBegin.HasValue || info.TakeOutEnd.HasValue))
            {

                if (request.IsRegularOpen && request.RegularType == Enum.RegularTypeEnum.Period && info.TakeOutBegin.HasValue && info.TakeOutEnd.HasValue)
                {
                    if (request.RegularBegin.Value > info.TakeOutBegin.Value || request.RegularEnd.Value < info.TakeOutEnd.Value)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "每日外送时段不能大于每日营业时段";
                        return result;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 保存餐饮基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveRepastConfig(SaveRepastConfigRequest request, Mc.MPUserIdentity.ContractModel.CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            var info = ShopBaseConfigRep.Get(o => o.MallID == request.MallID && o.ShopID == request.ShopID);
            if (info == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请先添加基础配置";
                return result;
            }
            result = CheckData(request, info);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            ShopBaseConfigRep.UpdateOne(x => x.ID == info.ID,
                   x => x
                   .Set(t => t.UpdateTime, DateTime.Now)
                   .Set(t => t.Updator, user.Updator)
                   .Set(t => t.UpdatorID, user.UpdatorID)
                   .Set(t => t.TakeOutBegin, request.TakeOutBegin)
                   .Set(t => t.TakeOutEnd, request.TakeOutEnd)
                   .Set(t => t.TakeOutDesc, request.TakeOutDesc)
                   .Set(t => t.DeliveryArea, request.DeliveryArea)
                   .Set(t => t.ShowTakeOutProduct, request.ShowTakeOutProduct)
                   .Set(t => t.StartAmount, request.StartAmount)
                   .Set(t => t.ShopPickUpConfigs, request.ShopPickUpConfigs)
                   );
            ShopShowConfigRep.UpdateMany(x => x.ShopID == info.ShopID, x => x.Set(t => t.ShowTakeOutProduct, request.ShowTakeOutProduct));
            return result;
        }

        private Result CheckData(SaveRepastConfigRequest request, ShopBaseConfig info)
        {
            var result = new Result();
            if (request.TakeOutBegin.HasValue || request.TakeOutEnd.HasValue)
            {
                if (!request.TakeOutBegin.HasValue || !request.TakeOutEnd.HasValue)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "每日外送时段不完整";
                    return result;
                }
                if (request.TakeOutBegin.HasValue && request.TakeOutEnd.HasValue)
                {
                    if (request.TakeOutBegin.Value >= request.TakeOutEnd.Value)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "每日外送时段结束时间需大于开始时间";
                        return result;
                    }
                }
                if (info.IsRegularOpen && info.RegularType == Enum.RegularTypeEnum.Period && request.TakeOutBegin.HasValue && request.TakeOutEnd.HasValue)
                {
                    if (info.RegularBegin.Value > request.TakeOutBegin.Value || info.RegularEnd.Value < request.TakeOutEnd.Value)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "每日外送时段不能大于每日营业时段";
                        return result;
                    }
                }
            }
            if (request.StartAmount < 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "起送费不正确";
                return result;
            }
            if (request.StartAmount > 0)
            {
                if (request.StartAmount * 100 != (int)(request.StartAmount * 100))
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "起送费最多保留两位小数";
                    return result;
                }
            }
            if (request.ShopPickUpConfigs == null || request.ShopPickUpConfigs.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择餐饮配送方式";
                return result;
            }
            if (!string.IsNullOrWhiteSpace(request.DeliveryArea) && request.DeliveryArea.Length > 5)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "配送范围说明最多5个字";
                return result;
            }
            foreach (var item in request.ShopPickUpConfigs)
            {
                if (item.TimeType == Enum.PickUpTimeType.DineIn)
                {
                    if (item.PickUpConfigIDList == null || item.PickUpConfigIDList.Count == 0)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "请选择堂食地点";
                        return result;
                    }
                }
                if (item.TimeType == Enum.PickUpTimeType.PreBookDay || item.TimeType == Enum.PickUpTimeType.PreBookHour)
                {
                    if (item.PickUpConfigIDList == null || item.PickUpConfigIDList.Count == 0)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "请选择及时配送地址";
                        return result;
                    }
                    if (item.Time <= 0)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "请填写超过预约时段小时/天配置";
                        return result;
                    }
                }
                if (item.TimeType == Enum.PickUpTimeType.PreBookDayToShop || item.TimeType == Enum.PickUpTimeType.PreBookHourToShop)
                {
                    if (item.PickUpConfigIDList == null || item.PickUpConfigIDList.Count == 0)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "请选择到店提货地址";
                        return result;
                    }
                    if (item.Time <= 0)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "请填写超过预约时段小时/天配置";
                        return result;
                    }
                }

            }
            return result;
        }
    }
}
