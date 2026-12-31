using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShoppingMall.Entity.Coupon;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using MongoDB.Bson;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.Enum;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.Web.Util;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using ShoppingMall.CMS.BusinessModel.Request;
using MongoDB.Driver;
using ShoppingMall.Entity.Other;

namespace ShoppingMall.CMS.Business
{
    public class PromotionCouponBusiness
    {
        #region GetInstance

        private static Lazy<PromotionCouponBusiness> _instance = new Lazy<PromotionCouponBusiness>(() => new PromotionCouponBusiness());
        public static PromotionCouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        PromotionCouponRepository PromotionCouponRep
        {
            get { return RepositoryContainer.Resolve<PromotionCouponRepository>(); }
        }

        DiscountCouponReceiveRepository DiscountCouponReceiveRep
        {
            get { return RepositoryContainer.Resolve<DiscountCouponReceiveRepository>(); }
        }


        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();


        /// <summary>
        /// 获取优惠券列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<PromotionCouponDomain> GetCouponList(DiscountCouponSearch search, bool isExport = false)
        {
            var result = new Result<PromotionCouponDomain>();
            result.Data = new PromotionCouponDomain();
            var res = PromotionCouponRep.GetList(search.MallId, search.CouponName, search.CouponCode, search.IsFold, search.CouponType, search.CouponStatus, search.PageIndex, search.PageSize);
            if (res.Item1 != null && res.Item1.Count > 0)
            {
                if (!isExport)
                {
                    result.Data.List = CouponList(res.Item1);
                }
                else
                {
                    result.Data.List = ModelConverter.ConvertObject<List<DiscountCoupon>, List<PromotionCouponDto>>(res.Item1);
                }
            }

            result.Data.Count = res.Item2;
            return result;
        }

        private List<PromotionCouponDto> CouponList(List<DiscountCoupon> list)
        {
            var result = new List<PromotionCouponDto>();
            result = ModelConverter.ConvertObject<List<DiscountCoupon>, List<PromotionCouponDto>>(list);
            var cvrSearchList = list.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRSearch
            {
                MallID = o.MallID,
                CVRID = o.CouponID
            }).ToList();
            if (cvrSearchList != null && cvrSearchList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDs(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDsParam { CVRSearchList = cvrSearchList });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (couponResponse.Data.CVRModelList != null && couponResponse.Data.CVRModelList.Count > 0)
                    {
                        result.ForEach(o =>
                        {
                            var CVRMode = couponResponse.Data.CVRModelList.FirstOrDefault(x => x.CVRID == o.CouponID);
                            if (CVRMode != null)
                            {
                                o.ExpDateStr = CVRMode.ExpDate;
                                o.BussinessStr = string.Join(",", CVRMode.ShopListDic.Values);
                                o.Quantity = CVRMode.StoreOverCount;
                            }
                        });
                    }
                }
                else
                {
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取实体
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<PromotionCouponDto> Get(long mallId, long id)
        {
            var result = new Result<PromotionCouponDto>();
            var info = PromotionCouponRep.Get(o => o.MallID == mallId && o.ID == id && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
            if (info == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到指定数据";
                return result;
            }
            result.Data = ModelConverter.ConvertObject<DiscountCoupon, PromotionCouponDto>(info);

            var res = GetCoupon(mallId, info.CouponCode, info.CouponCategory);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "获取券信息失败:" + res.Message;
                return result;
            }
            var coupon = res.Data;
            result.Data.Quantity = coupon?.StoreOverCount ?? 0;
            result.Data.ExpDateStr = coupon?.YXQ;
            result.Data.BussinessStr = coupon?.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification ? "全部商户" : coupon?.ShopNameList;
            result.Data.ShopIdList = coupon?.ShopIDList ?? new List<long>();
            List<PromotionCouponSkuItem> items = new List<PromotionCouponSkuItem>();
            if (info.SupportProduct && info.SkuList?.Count > 0)
            {
                ShopBaseConfig groupShopBaseConfig = null;
                var virtulShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(info.MallID);
                var data = ProductBusiness.GetInstance.GetProductAndSpecListBySkuIds(info.MallID, info.SkuList.Select(x => x.PropertyValueIds).ToList()).Data;
                if (data.Products.Exists(x => x.GroupID > 0 && x.MallID != mallId))
                {
                    var mallConfig = MallConfigBusiness.GetInstance.Get(mallId)?.Data ?? new Entity.MallConfig();
                    groupShopBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(0, 0, mallConfig.GroupID);
                }
                foreach (var item in data.ProductSpecs)
                {
                    var product = data.Products.FirstOrDefault(t => t.ID == item.ProductID);
                    if (product == null) { continue; }
                    var specExpense = data.ProductSpecExpenses.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == item.ID);
                    if (specExpense == null) { continue; }
                    var photoFullUrl = "";
                    var photo = data.PhotoUrls.FirstOrDefault(t => t.RID == item.ProductID);
                    var photoUrl = photo?.Url;
                    if (photo != null)
                    {
                        photoFullUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                    }
                    var shopName = product.ShopID == BusinessConfig.VirtulShopID ? virtulShopName : data.Shops.FirstOrDefault(t => t.ShopID == product.ShopID)?.ShopName;
                    if (product.GroupID > 0 && product.MallID != mallId)
                    {
                        shopName = groupShopBaseConfig?.ShopName ?? shopName;
                    }
                    items.Add(new PromotionCouponSkuItem
                    {
                        ProductID = item.ProductID,
                        PropertyValueIds = item.PropertyValueIds,
                        PropertyValueNames = item.PropertyValueNames,
                        PhotoUrl = photoUrl,
                        ProductCode = product.Code,
                        ProductName = product.Name,
                        ShopName = shopName,
                        StoreCount = item.StoreCount,
                        SumPrice = specExpense.SumPrice,
                        PhotoFullUrl = photoFullUrl,
                        IsInvalid = coupon.Verification != Mc.CouponCenter.Enum.VerificationType.MallVerification && !coupon.ShopIDList.Contains(item.ShopID)
                    });
                }
            }
            result.Data.SkuList = items;
            return result;
        }

        /// <summary>
        /// 新增或更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result<DiscountCoupon> AddOrUpdate(DiscountCoupon model)
        {
            var result = new Result<DiscountCoupon>();
            try
            {
                Result checkRes = CheckData(model);
                if (checkRes.Code != CodeEnum.Success)
                {
                    result.Code = checkRes.Code;
                    result.Message = checkRes.Message;
                    return result;
                }
                var m = new DiscountCoupon();
                BsonDocument oldBsonDocument = null;
                if (model.ID != 0)
                {
                    m = PromotionCouponRep.Get(o => o.ID == model.ID && o.MallID == model.MallID && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
                    oldBsonDocument = m.ToBsonDocument();
                    if (m == null)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "参数错误";
                        return result;
                    }
                    var info = PromotionCouponRep.Get(o => o.ID != model.ID && o.CouponCode == model.CouponCode && o.CouponID == model.CouponID && o.MallID == model.MallID && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
                    if (info != null)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "该优惠券已经存在，请重新选择";
                        return result;
                    }
                }
                else
                {
                    var info = PromotionCouponRep.Get(o => o.CouponID == model.CouponID && o.CouponCode == model.CouponCode && o.MallID == model.MallID && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
                    if (info != null)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "该优惠券已经存在，请重新选择";
                        return result;
                    }

                    var res = GetCouponInfo(model.MallID, model.CouponCode, model.CouponCategory);
                    if (res.Code != CodeEnum.Success)
                    {
                        result.Code = res.Code;
                        result.Message = res.Message;
                        return result;
                    }
                    //校验券码是否存在
                    checkRes = CheckCouponCode(res, model);
                    if (checkRes.Code != CodeEnum.Success)
                    {
                        result.Code = checkRes.Code;
                        result.Message = checkRes.Message;
                        return result;
                    }

                    m.DiscountCouponStatus = DiscountCouponStatus.OffLine;
                    m.CreateTime = DateTime.Now;
                    m.Creator = model.Creator;
                    m.CreatorID = model.CreatorID;
                    m.CouponID = model.CouponID;
                    m.CouponCode = model.CouponCode;
                    m.CouponType = model.CouponType;
                    m.CouponCategory = model.CouponCategory;
                }
                m.CouponName = model.CouponName;
                m.UpdateTime = DateTime.Now;
                m.Updator = model.Creator;
                m.UpdatorID = model.CreatorID;
                m.IsFold = model.IsFold;
                m.JoinLimitList = model.JoinLimitList;
                m.MallID = model.MallID;
                m.SupportProduct = model.SupportProduct;
                m.CouponAndMoneyOff = model.CouponAndMoneyOff;
                m.SkuList = model.SkuList ?? new List<CouponSkuDto>();

                //如果是集团券默认券名称就是 集团券
                //if (m.CouponCategory == Enum.CouponCategoryEnum.Group)
                //{
                //    m.CouponName = "集团券";
                //}

                if (model.ID == 0)
                {
                    PromotionCouponRep.InsertOne(m);
                    //不是商场券 不可以投放
                    if (m.CouponCategory == Enum.CouponCategoryEnum.Mall)
                    {
                        ///添加发券配置记录
                        var receiveModel = new DiscountCouponReceive();
                        receiveModel.MallID = m.MallID;
                        receiveModel.CouponID = m.CouponID;
                        receiveModel.DiscountCouponID = m.ID;
                        receiveModel.CreateTime = DateTime.Now;
                        receiveModel.Creator = model.Creator;
                        receiveModel.CreatorID = model.CreatorID;
                        receiveModel.UpdateTime = DateTime.Now;
                        receiveModel.Updator = model.Creator;
                        receiveModel.UpdatorID = model.CreatorID;
                        receiveModel.ReceiveStatus = Enum.DiscountCouponReceiveStatus.UnAvailable;
                        DiscountCouponReceiveRep.InsertOne(receiveModel);
                    }
                }
                else
                {
                    PromotionCouponRep.UpdateOne(o => o.ID == m.ID, m, oldBsonDocument);
                }
                result.Data = m;
                result.Code = CodeEnum.Success;
                return result;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
                return result;
            }

        }

        /// <summary>
        /// 校验券码是否存在
        /// </summary>
        /// <param name="res"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private Result CheckCouponCode(Result<CouponDomain> res, DiscountCoupon model)
        {
            var result = new Result();
            if (model.CouponCategory == CouponCategoryEnum.Group)
            {
                // 校验 
                var groupCodeRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetDistributionForGroupRule(new Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetDistributionForGroupRuleRequest
                {
                    GroupRuleNo = model.CouponCode,
                    MallID = model.MallID
                });
                if (groupCodeRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = groupCodeRes.Message;
                    return result;
                }
                var mallRuleNo = groupCodeRes.Data?.FirstOrDefault(x => x.MallID == model.MallID)?.MallRuleNo ?? "";
                if (string.IsNullOrWhiteSpace(mallRuleNo))
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "该集团券未分配给该商场，请分配后重试";
                    return result;
                }
                var info = PromotionCouponRep.Get(o => o.CouponCode == mallRuleNo && o.MallID == model.MallID && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
                if (info != null)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "该集团券对应的优惠券已经存在，请重新选择";
                    return result;
                }

            }
            else if (!string.IsNullOrWhiteSpace(res.Data.GroupRuleNo))
            {
                var info = PromotionCouponRep.Get(o => o.CouponCode == res.Data.GroupRuleNo && o.MallID == model.MallID && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
                if (info != null)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "该优惠券对应的集团券已经存在，请重新选择";
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private Result CheckData(DiscountCoupon model)
        {
            var result = new Result();
            if (model.CouponID == 0 && model.CouponCategory == Enum.CouponCategoryEnum.Mall)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择优惠券";
                return result;
            }
            if (string.IsNullOrEmpty(model.CouponCode))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = model.CouponCategory == Enum.CouponCategoryEnum.Group ? "请填写集团券模板编号" : "请选择优惠券";
                return result;
            }
            var perUsedLimit = model.JoinLimitList.FirstOrDefault(o => o.JoinLimitType == Enum.DiscountCouponJoinLimitType.PerUsedLimit)?.Quantity ?? 0;
            var orderUsedLimit = model.JoinLimitList.FirstOrDefault(o => o.JoinLimitType == Enum.DiscountCouponJoinLimitType.OrderUsedLimit)?.Quantity ?? 0;
            if (perUsedLimit == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请填写单人使用上限";
                return result;
            }
            if (orderUsedLimit == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "单笔订单使用上限";
                return result;
            }
            if (perUsedLimit < orderUsedLimit)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "单人使用上限需大于单笔订单使用上限";
                return result;
            }
            if (model.SupportProduct && (model.SkuList == null || model.SkuList.Count == 0 || model.SkuList.All(x => string.IsNullOrWhiteSpace(x.PropertyValueIds))))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择适用商品";
                return result;
            }
            if (model.SupportProduct && model.SkuList.Count > 500)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "最多可添加500件商品";
                return result;
            }
            if (!model.SupportProduct)
            {
                model.SkuList = new List<CouponSkuDto>();
            }
            else
            {
                model.SkuList = model.SkuList.Distinct(x => x.PropertyValueIds).ToList();
                var productIds = model.SkuList.Select(x => x.ProductID).Distinct().ToList();
                var skuIds = model.SkuList.Select(x => x.PropertyValueIds).Distinct().ToList();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var productSpecCount = work.ProductSpec.Count(x => productIds.Contains(x.ProductID) && skuIds.Contains(x.PropertyValueIds) && x.Status == Mc.Mall.Enum.Status.Normal);
                    if (productSpecCount != skuIds.Count)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "参数错误，未查询到指定数据得商品sku";
                        return result;
                    }

                }
            }
            model.SkuList = model.SkuList?.Where(x => !string.IsNullOrWhiteSpace(x.PropertyValueIds))?.Distinct(x => x.PropertyValueIds).ToList() ?? new List<CouponSkuDto>();
            return result;
        }

        /// <summary>
        /// 选择券时检查券是否已经新建
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="couponId"></param>
        /// <returns></returns>
        public Result<bool> CheckCouponExist(long mallId, long couponId)
        {
            var result = new Result<bool>();
            if (mallId == 0 || couponId == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数异常";
                return result;
            }
            var info = PromotionCouponRep.Get(o => o.CouponID == couponId && o.MallID == mallId && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
            result.Code = CodeEnum.Success;
            result.Data = info != null;
            return result;

        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public Result<bool> UpdateStatus(long mallId, long id, Enum.DiscountCouponStatus status, long userId, string userName)
        {
            var result = new Result<bool>();
            try
            {
                var info = PromotionCouponRep.Get(o => o.ID == id && o.MallID == mallId);
                if (info == null)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "参数异常";
                    result.Data = false;
                    return result;
                }
                BsonDocument oldBsonDocument = info.ToBsonDocument();

                info.Updator = userName;
                info.UpdatorID = userId;
                info.UpdateTime = DateTime.Now;
                switch (status)
                {
                    case Enum.DiscountCouponStatus.Online:
                        var res = GetCoupon(info.MallID, info.CouponCode, info.CouponCategory);
                        if (res.Code != CodeEnum.Success || res.Data == null)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = res.Message;
                            result.Data = false;
                            return result;
                        }
                        var data = ModelConverter.ConvertObject<GetRules_Out, CouponDomain>(res.Data);
                        //校验券码是否存在
                        var checkRes = CheckCouponCode(Result<CouponDomain>.Success(data), info);
                        if (checkRes.Code != CodeEnum.Success)
                        {
                            result.Code = checkRes.Code;
                            result.Message = checkRes.Message;
                            result.Data = false;
                            return result;
                        }
                        break;
                    case Enum.DiscountCouponStatus.OffLine:
                        //活动下线与投放无关 客户也可以选择领 但是C端不能使用
                        break;
                    case Enum.DiscountCouponStatus.deleted:
                        //只有商场券才有投放记录
                        if (info.CouponCategory == Enum.CouponCategoryEnum.Mall)
                        {
                            DeleteForReceive(mallId, info.ID, info.CouponID, info.CouponType, userId, userName);
                        }
                        break;
                    default:
                        break;
                }
                info.DiscountCouponStatus = status;
                PromotionCouponRep.UpdateOne(o => o.ID == id, info, oldBsonDocument);
                result.Code = CodeEnum.Success;
                result.Data = true;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
                result.Data = false;
            }

            return result;
        }

        private void DeleteForReceive(long mallId, long discountCouponId, long couponId, Enum.CouponType couponType, long userId, string userName)
        {
            var info = DiscountCouponReceiveRep.Get(o => o.MallID == mallId && o.DiscountCouponID == discountCouponId && o.CouponID == couponId && o.ReceiveStatus != Enum.DiscountCouponReceiveStatus.deleted);
            if (info == null)
            {
                throw new Exception("数据有误");
            }
            BsonDocument oldBsonDocument = info.ToBsonDocument();
            info.Updator = userName;
            info.UpdatorID = userId;
            info.UpdateTime = DateTime.Now;
            if (info.BussID != 0 && info.ReceiveStatus == Enum.DiscountCouponReceiveStatus.Available)
            {
                PutInCoupon(userId, userName, couponType, new CouponReceiveParam
                {
                    CouponId = couponId,
                    DiccountCouponId = info.ID,
                    Id = info.BussID,
                    MallId = mallId,
                    ReceiveLimitList = info.ReceiveLimitList,
                    Total = info.ReceiveTotal.HasValue ? (int)info.ReceiveTotal.Value : 0,
                    Type = 3,
                    UserId = userId,
                    UserName = userName
                }, info.BussID);
            }

            info.ReceiveStatus = Enum.DiscountCouponReceiveStatus.deleted;
            DiscountCouponReceiveRep.UpdateOne(o => o.ID == info.ID, info, oldBsonDocument);
        }

        /// <summary>
        /// 根据券码获取券模板信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="couponCode"></param>
        /// <param name="couponCategory">1 商场券  2 集团券</param>
        /// <returns></returns>
        public Result<CouponDomain> GetCouponInfo(long mallID, string couponCode, CouponCategoryEnum couponCategory = CouponCategoryEnum.Mall)
        {
            var result = new Result<CouponDomain>();
            couponCode = couponCode.Trim();
            var coupon = PromotionCouponRep.Get(o => o.CouponCode == couponCode && o.CouponCategory == couponCategory && o.MallID == mallID && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
            if (coupon != null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "券已存在，请重新输入";
            }
            var res = GetCoupon(mallID, couponCode, couponCategory);
            if (res.Code != CodeEnum.Success || res.Data == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<GetRules_Out, CouponDomain>(res.Data);
            return result;
        }

        /// <summary>
        /// 获取券模板详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="couponCode"></param>
        /// <param name="couponCategory"></param>
        /// <returns></returns>
        private Result<GetRules_Out> GetCoupon(long mallID, string couponCode, CouponCategoryEnum couponCategory)
        {
            var result = new Result<GetRules_Out>();
            long groupId = 0;
            long mid = mallID;
            string groupCouponCode = "";
            string mallCouponCode = couponCode;
            Mc.Coupon.API.ContractModel.Enum.BlevelType blevelType = Mc.Coupon.API.ContractModel.Enum.BlevelType.Mall_GroupToMall_ShopToMall;
            if (couponCategory == CouponCategoryEnum.Group)
            {
                groupId = GetGroupID(mallID);
                if (groupId <= 0)
                {
                    result.SetError("当前商场不支持集团券，请确认后操作");
                    return result;
                }
                mid = 0;
                groupCouponCode = couponCode;
                mallCouponCode = "";
                blevelType = Mc.Coupon.API.ContractModel.Enum.BlevelType.Group;
            }
            var param = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetRulesParam
            {
                MallID = mid,
                PlatformRuleNo = mallCouponCode,
                GroupID = groupId,
                GroupRuleNo = groupCouponCode,
                pageIndex = 1,
                pageSize = 1,
                PlatformType = 1,
                BlevelType = blevelType
            };
            var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRules(param);
            if (response.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                var data = response.Data;
                if (data != null && data.GetRulesList != null && data.GetRulesList.Count > 0)
                {
                    var info = data.GetRulesList.FirstOrDefault();
                    if (info.Type != Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon && info.Type != Mc.CouponCenter.Enum.CardVoucherType.Vouchers)
                    {
                        result.SetError("目前只支持代金券与折扣券");
                        return result;
                    }
                    if (groupId > 0 && (info.JoinMallList == null || info.JoinMallList?.Count(x => x.ID == mallID) == 0))
                    {
                        result.SetError("当前集团券不支持该商场");
                        return result;
                    }
                    result.Data = info;
                }
                else
                {
                    result.SetError("券编号有误，请重新输入");
                    return result;
                }
            }
            else
            {
                result.SetError("券信息查询失败");
                return result;
            }

            return result;
        }



        #region 发券配置
        /// <summary>
        /// 获取发券投放列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<DiscountCouponReceiveDomain> GetReceiveList(DiscountCouponReceiveSearch search)
        {
            var result = new Result<DiscountCouponReceiveDomain>();
            result.Data = new DiscountCouponReceiveDomain();
            var couponIds = new List<long>();
            var couponList = new List<PromotionCouponDto>();
            result.Data.List = new List<DiscountCouponReceiveDto>();
            if (!string.IsNullOrEmpty(search.CouponName) || !string.IsNullOrEmpty(search.CouponCode))
            {
                var res = PromotionCouponRep.GetList(search.MallId, search.CouponName, search.CouponCode, null, null, null, search.PageIndex, search.PageSize);
                couponList = CouponList(res.Item1);
                couponIds = res.Item1.Select(o => o.CouponID).ToList();
                if (couponList == null || couponList.Count == 0)
                {
                    return result;
                }
            }
            var receiveList = DiscountCouponReceiveRep.GetList(search.MallId, couponIds, search.PageIndex, search.PageSize);
            if (string.IsNullOrEmpty(search.CouponName) && string.IsNullOrEmpty(search.CouponCode))
            {
                ///to 根据discountCouponId 集合获取券规则表信息
                var res = PromotionCouponRep.GetListByIds(search.MallId, receiveList.Item1.Select(o => o.DiscountCouponID).ToList());
                couponList = CouponList(res);
            }
            result.Data.Count = receiveList.Item2;
            if (receiveList.Item1 != null && receiveList.Item1.Count > 0)
            {
                result.Data.List = ReceiveList(receiveList.Item1, search.MallId);
                result.Data.List.ForEach(x =>
                {
                    var info = couponList.FirstOrDefault(o => o.ID == x.DiscountCouponID);
                    if (info != null)
                    {
                        x.ExpDateStr = info.ExpDateStr;
                        x.CouponName = info.CouponName;
                        x.BussinessStr = info.BussinessStr;
                        x.CouponCode = info.CouponCode;
                        x.Quantity = info.Quantity;
                    }

                });
            }

            return result;

        }

        private List<DiscountCouponReceiveDto> ReceiveList(List<DiscountCouponReceive> list, long mallId)
        {
            var dtoList = ModelConverter.ConvertObject<List<DiscountCouponReceive>, List<DiscountCouponReceiveDto>>(list);
            var PICMIDList = list.Where(o => o.BussID != 0).Select(o => o.BussID).ToList();
            if (PICMIDList != null && PICMIDList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDs(new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.GetPutListByIDsParam
                {
                    MallID = mallId,
                    PICMIDList = PICMIDList
                });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    dtoList.ForEach(x =>
                    {
                        if (x.BussID != 0)
                        {
                            var info = couponResponse.Data.FirstOrDefault(o => o.ID == x.BussID);
                            if (info != null)
                            {
                                x.Surplus = info.StoreOverGount;
                            }
                        }
                    });
                }
                else
                {
                    throw new Exception("查询券投放记录出错");
                }
            }
            return dtoList;
        }
        /// <summary>
        /// 券投放
        /// </summary>
        /// <returns></returns>
        public Result<bool> CouponReceive(CouponReceiveParam param, long userId, string userName)
        {
            var result = new Result<bool>();
            try
            {
                result.Code = CodeEnum.Success;
                result.Data = true;
                if (param.Id == 0 || param.MallId == 0)
                {
                    throw new Exception("参数错误");
                }
                var coupon = PromotionCouponRep.Get(o => o.CouponID == param.CouponId && o.ID == param.DiccountCouponId && o.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted);
                if (coupon == null)
                {
                    throw new Exception("活动不存在，请核对");
                }
                var couponRec = DiscountCouponReceiveRep.Get(o => o.ID == param.Id);
                if (couponRec == null)
                {
                    throw new Exception("参数错误");
                }
                if (param.Total.Value < 0 && couponRec.ReceiveTotal <= System.Math.Abs(param.Total.Value))
                {
                    throw new Exception("必须小于已投放量");
                }
                var perGetLimit = param.ReceiveLimitList.FirstOrDefault(o => o.ReceiveLimitType == Enum.DiscountCouponReceiveLimitType.PerGetLimit).Quantity;
                var dailyPerGetLimit = param.ReceiveLimitList.FirstOrDefault(o => o.ReceiveLimitType == Enum.DiscountCouponReceiveLimitType.DailyPerGetLimit).Quantity;
                if (!perGetLimit.HasValue)
                {
                    throw new Exception("请输入人均领取上限");
                }
                if (!dailyPerGetLimit.HasValue)
                {
                    throw new Exception("请输入人均每日领取上限");
                }
                var _perGetLimit = couponRec.ReceiveLimitList?.FirstOrDefault(o => o.ReceiveLimitType == Enum.DiscountCouponReceiveLimitType.PerGetLimit)?.Quantity ?? 0;
                if (param.Total == 0 && perGetLimit.Value != _perGetLimit && perGetLimit.Value > param.Surplus)
                {
                    if (param.Type == 2)
                    {
                        throw new Exception("人均领取上限不能大于剩余量");
                    }
                    throw new Exception("人均领取上限不能大于投放总量");
                }
                var _dailyPerGetLimit = couponRec.ReceiveLimitList?.FirstOrDefault(o => o.ReceiveLimitType == Enum.DiscountCouponReceiveLimitType.DailyPerGetLimit)?.Quantity ?? 0;
                if (param.Total == 0 && dailyPerGetLimit.Value != _dailyPerGetLimit && dailyPerGetLimit.Value > param.Surplus)
                {
                    if (param.Type == 2)
                    {
                        throw new Exception("人均领取上限不能大于剩余量");
                    }
                    throw new Exception("人均每日领取上限不能大于投放总量");
                }

                if (param.Total == 0 && dailyPerGetLimit.Value == _dailyPerGetLimit && perGetLimit.Value == _perGetLimit)
                {
                    throw new Exception("不能与原始值相同");
                }
                if (dailyPerGetLimit.Value > perGetLimit.Value)
                {
                    throw new Exception("人均每日领取上限不能大于人均领取上限");
                }
                var bussId = PutInCoupon(userId, userName, coupon.CouponType, param, couponRec.BussID);
                UpdateDiscountCouponRevive(param, bussId, userId, userName, param.Type == 3);
                return result;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Data = false;
                result.Message = e.Message;
                return result;
            }


        }

        /// <summary>
        /// 更新投放表记录
        /// </summary>
        /// <param name="param"></param>
        /// <param name="bussId"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="isDelete"></param>
        private void UpdateDiscountCouponRevive(CouponReceiveParam param, long bussId, long userId, string userName, bool isDelete = false)
        {
            var info = DiscountCouponReceiveRep.Get(o => o.MallID == param.MallId && o.ID == param.Id && o.ReceiveStatus != Enum.DiscountCouponReceiveStatus.deleted);
            if (info == null)
            {
                throw new Exception("参数有误");
            }
            BsonDocument oldBsonDocument = info.ToBsonDocument();
            if (!isDelete)
            {
                if (param.Total.HasValue)
                {
                    info.ReceiveTotal = info.ReceiveTotal.HasValue ? info.ReceiveTotal + param.Total.Value : param.Total.Value;
                }
                info.ReceiveLimitList = param.ReceiveLimitList;
                info.BussID = bussId;
            }
            else
            {
                info.ReceiveTotal = null;
                info.ReceiveLimitList.ForEach(o =>
                {
                    o.Quantity = null;
                });
                info.BussID = 0;
            }

            info.UpdateTime = DateTime.Now;
            info.Updator = userName;
            info.UpdatorID = userId;
            switch (param.Type)
            {
                case 1:
                    info.ReceiveStatus = Enum.DiscountCouponReceiveStatus.Available;
                    break;
                case 2:
                    info.ReceiveStatus = Enum.DiscountCouponReceiveStatus.Available;
                    break;
                case 3:
                    info.ReceiveStatus = Enum.DiscountCouponReceiveStatus.UnAvailable;
                    break;
                default:
                    break;
            }

            DiscountCouponReceiveRep.UpdateOne(o => o.ID == param.Id, info, oldBsonDocument);
        }

        /// <summary>
        /// 请求券中心投放接口 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="couponType"></param>
        /// <param name="param"></param>
        /// <param name="putInCoupon"></param>
        /// <param name="type">1 新增 2 修改 3 删除</param>
        /// <returns></returns>
        private long PutInCoupon(long userId, string userName, Enum.CouponType couponType, CouponReceiveParam param, long putInId = 0)
        {
            int type = param.Type;
            var cType = couponType == Enum.CouponType.DiscountCoupon ? Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon : couponType == Enum.CouponType.Vouchers ? Mc.CouponCenter.Enum.CardVoucherType.Vouchers : Mc.CouponCenter.Enum.CardVoucherType.None;
            long? perGetLimit = param.ReceiveLimitList?.FirstOrDefault(o => o.ReceiveLimitType == Enum.DiscountCouponReceiveLimitType.PerGetLimit)?.Quantity;
            long? dailyPerGetLimit = param.ReceiveLimitList?.FirstOrDefault(o => o.ReceiveLimitType == Enum.DiscountCouponReceiveLimitType.DailyPerGetLimit)?.Quantity;
            var putInParam = new PutInCouponEntity
            {
                ID = putInId,
                CardVoucherRuleID = param.CouponId,
                Type = cType,
                PutInChannelID = DataDict.Coupon_Channel_Shopping,
                StoreCount = param.Total.Value,

                EPMaxGet = perGetLimit.HasValue ? (int)perGetLimit.Value : 0,//每人领取上限
                IsEPMaxGetInfinite = !perGetLimit.HasValue || perGetLimit.Value == 0,//是否开启每日无限领取

                EDMaxGet = 0,// 每日最多领取数量（输入数字正整数）
                IsEDMaxGetInfinite = true,//是否开启每日无限领取

                EPEDMaxGet = dailyPerGetLimit.HasValue ? (int)dailyPerGetLimit.Value : 0,//  每人每日最多领取数量（输入数字正整数）
                IsEPEDMaxGetInfinite = !dailyPerGetLimit.HasValue || dailyPerGetLimit.Value == 0,//否开启每人每日无限领取
                ThirdPartyID = param.DiccountCouponId + "",
                ThirdPartyName = "电商投放" + param.MallId + ""
            };
            var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
            {
                AddPutInCoupon = type == 1 ? new List<PutInCouponEntity> { putInParam } : new List<PutInCouponEntity>(),
                UpdatePutInCoupon = type == 2 ? new List<PutInCouponEntity> { putInParam } : new List<PutInCouponEntity>(),
                DeletePutInCoupon = type == 3 ? new List<PutInCouponEntity> { putInParam } : new List<PutInCouponEntity>(),

                MallID = param.MallId,
                UserID = userId,
                UserName = userName,

            });
            if (response.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (type == 1)
                    return response.Data.ItemResult[param.DiccountCouponId + ""].PutInID;//新增的时候返回新的投放记录Id
                else
                    return putInId;
            }
            else
            {
                throw new Exception("调起券中心投放接口报错");
            }
        }
        #endregion


        #region 优惠核心添加配置

        /// <summary>
        /// 添加优惠核心配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="needOpen"></param>
        public void UpdatePromotionSetting(long mallID, bool needOpen = true)
        {
            //var result = Task.Run(async () =>
            //    {
            //        return await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.SetDiscountDic(new Mc.Park.DiscountService.ContractModel.SetDiscountDicRequest
            //        {
            //            MallID = mallID,
            //            BusiType = 1,
            //            needOpen = needOpen,
            //            BusiID = "",
            //        });
            //    }).Result;
        }
        /// <summary>
        /// 添加优惠核心配置互斥规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="needOpen"></param>
        public void SetPromotionmulti(long mallID)
        {
            //var result = Task.Run(async () =>
            //{
            //    return await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.SetDiscountDicMulti(new Mc.Park.DiscountService.ContractModel.SetDiscountDicRequest
            //    {
            //        MallID = mallID,
            //        BusiType = 1,
            //        BusiID = "",
            //    });
            //}).Result;
        }
        #endregion

        /// <summary>
        ///券活动 刷数据接口
        /// </summary>
        [Obsolete("废弃")]
        public void DiscountCouponCagegoryUpdate()
        {
            PromotionCouponRep.UpdateMany(x => x.CouponCategory != Enum.CouponCategoryEnum.Group, t => t.Set(x => x.CouponCategory, Enum.CouponCategoryEnum.Mall));
        }


        /// <summary>
        /// 活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> Exprot(DiscountCouponSearch request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.CouponList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallId, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/coupon/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetCouponList(request, true).Data?.Count ?? 0;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }

            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;

            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetCouponList(request, true);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data?.List ?? new List<PromotionCouponDto>(), tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;

        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="promotionCouponDtos"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<PromotionCouponDto> data, string tempFilePath, string fileName)
        {
            List<PCouponExcelModel> table = new List<PCouponExcelModel>();
            foreach (var item in data)
            {
                PCouponExcelModel m = new PCouponExcelModel();

                m.CouponName = item.CouponName;
                m.CouponCode = item.CouponCode;
                m.CouponType = item.CouponType.GetDescription();
                m.PerUsedLimit = item.JoinLimitList.Where(o => o.JoinLimitType == ShoppingMall.Enum.DiscountCouponJoinLimitType.PerUsedLimit).Select(o => o.Quantity).FirstOrDefault();
                m.OrderUsedLimit = item.JoinLimitList.Where(o => o.JoinLimitType == ShoppingMall.Enum.DiscountCouponJoinLimitType.OrderUsedLimit).Select(o => o.Quantity).FirstOrDefault();
                m.Status = item.DiscountCouponStatus == ShoppingMall.Enum.DiscountCouponStatus.Online ? "已上线" : "已下线";
                table.Add(m);
            }

            new ExcelUtils<PCouponExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);

        }

        /// <summary>
        /// 获取当前商场的集团id
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private long GetGroupID(long mallID)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = mallID
            });
            if (res.Code != 1)
            {
                throw new Exception("获取商场信息失败");
            }
            return res.Data?.GroupID ?? 0;
        }

        /// <summary>
        /// 批量上下架
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <param name="isOnline"></param>
        /// <returns></returns>
        public Result BatachOperate(DiscountCouponBatchRequest request, CMSUserSModel currentCMSUser, bool isOnline)
        {
            if (request.ActIDList.Count == 0)
            {
                return Result.Error(CodeEnum.ParamError, "请选择活动");
            }
            var discountCouponStatus = DiscountCouponStatus.Online;
            if (!isOnline)
            {
                discountCouponStatus = DiscountCouponStatus.OffLine;
            }
            PromotionCouponRep.UpdateMany(x => x.MallID == request.MallID && request.ActIDList.Contains(x.ID) && x.DiscountCouponStatus != discountCouponStatus, x => x.Set(t => t.DiscountCouponStatus, discountCouponStatus)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.Name).Set(t => t.UpdatorID, currentCMSUser.ID));
            return Result.Success();
        }
    }
}
