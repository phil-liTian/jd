using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.Business.SCActivityItem;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.SCActivity;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 补差
    /// </summary>
    public class SCActivityBusiness
    {
        #region GetInstance

        private static Lazy<SCActivityBusiness> _instance = new Lazy<SCActivityBusiness>(() => new SCActivityBusiness());
        public static SCActivityBusiness GetInstance => _instance.Value;
        private SCActivityBusiness()
        { }
        #endregion

        #region repo

        /// <summary>
        /// 补差 活动仓储
        /// </summary>
        SCActivityRepository SCActivityRep => RepositoryContainer.Resolve<SCActivityRepository>();

        /// <summary>
        /// 优惠券 活动仓储
        /// </summary>
        PromotionCouponRepository PromotionCouponRep => RepositoryContainer.Resolve<PromotionCouponRepository>();

        /// <summary>
        /// 秒杀 活动仓储
        /// </summary>
        SeckillRepository SeckillRep => RepositoryContainer.Resolve<SeckillRepository>();

        /// <summary>
        /// 拼团 活动仓储
        /// </summary>
        GroupActivityRepository GroupActivityRep => RepositoryContainer.Resolve<GroupActivityRepository>();

        /// <summary>
        /// 拼团内容 仓储
        /// </summary>
        GroupItemsRepository GroupItemsRep => RepositoryContainer.Resolve<GroupItemsRepository>();

        /// <summary>
        /// 拼团阶梯价格 仓储
        /// </summary>
        GroupLadderItemsRepository GLadderItemsRep => RepositoryContainer.Resolve<GroupLadderItemsRepository>();

        /// <summary>
        /// 满减活动 仓储
        /// </summary>
        MoneyOffRepository MoneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        #endregion


        #region api

        /// <summary>
        /// 获取列表
        /// </summary>
        public PageResult<List<SCActivityModel>> GetList(SCActivityRequest request)
        {
            var result = new PageResult<List<SCActivityModel>>();
            try
            {
                // 获取列表
                var list = SCActivityRep.GetList(request.MallID, request.RefType, request.ActivityStartDate, request.ActivityEndDate, request.IsOnline, request.PageIndex, request.PageSize);
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(list);
                var SCActivityModels = Newtonsoft.Json.JsonConvert.DeserializeObject<List<SCActivityModel>>(json);

                SCActivityItemFactory.GetInstance.GetItem(request, list, SCActivityModels);
                //if (request.RefType == Enum.SCActivity.RefType.DiscountCoupon)
                //{
                //    #region 优惠券

                //    var disCouponIds = list.Select(x => x.RefID).ToList();

                //    var disCouponList = PromotionCouponRep.GetListAllByIds(request.MallID, disCouponIds);

                //    var disCouponModels = JsonConvert.DeserializeObject<List<SCDiscountCouponModel>>(JsonConvert.SerializeObject(disCouponList));

                //    foreach (var scActivityModel in SCActivityModels)
                //    {
                //        var disCouponModel = disCouponModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                //        scActivityModel.SCDiscountCouponModel = disCouponModel;
                //    }

                //    #endregion
                //}

                //else if (request.RefType == Enum.SCActivity.RefType.SecKill)
                //{
                //    #region 秒杀

                //    var secKillIds = list.Select(x => x.RefID).ToList();

                //    var secKillList = SeckillRep.GetList(o => o.MallID == request.MallID && secKillIds.Contains(o.ID));

                //    var scSecKillModels = JsonConvert.DeserializeObject<List<SCSecKillModel>>(JsonConvert.SerializeObject(secKillList));

                //    foreach (var scActivityModel in SCActivityModels)
                //    {
                //        var scSecKillModel = scSecKillModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                //        scActivityModel.SCSecKillModel = scSecKillModel;
                //    }

                //    #endregion
                //}

                //else if (request.RefType == Enum.SCActivity.RefType.Group)
                //{
                //    #region 拼团

                //    var gaIds = list.Select(x => x.RefID).ToList();

                //    var gaList = GroupActivityRep.GetList(o => o.MallID == request.MallID && gaIds.Contains(o.ID));

                //    var scGroupModels = JsonConvert.DeserializeObject<List<SCGroupModel>>(JsonConvert.SerializeObject(gaList));

                //    foreach (var scActivityModel in SCActivityModels)
                //    {
                //        var scGroupModel = scGroupModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                //        scActivityModel.SCGroupModel = scGroupModel;
                //    }

                //    #endregion
                //}
                //else if (request.RefType == Enum.SCActivity.RefType.MoneyOff)
                //{
                //    #region 满减

                //    var moneyOffIds = list.Select(x => x.RefID).ToList();

                //    var moneyOffList = MoneyOffRep.GetList(o => o.MallID == request.MallID && moneyOffIds.Contains(o.ID));

                //    var scMoneyOffModels = JsonConvert.DeserializeObject<List<SCMoneyOffModel>>(JsonConvert.SerializeObject(moneyOffList));

                //    foreach (var scActivityModel in SCActivityModels)
                //    {
                //        var scMoneyOffModel = scMoneyOffModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                //        scActivityModel.SCMoneyOffModel = scMoneyOffModel;
                //    }

                //    #endregion 
                //}

                result.Data = SCActivityModels;
                result.Count = SCActivityRep.GetCount(request.MallID, request.RefType, request.ActivityStartDate, request.ActivityEndDate, request.IsOnline);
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
        /// 获取补差活动详情
        /// </summary>
        public Result<SCActivity> GetDetail(SCActivityGetDetailRequest request)
        {
            var result = new Result<SCActivity>();
            try
            {
                var entity = SCActivityRep.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }
                result.Data = entity;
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
        /// 查询不同RefType下的活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<SCRefListModel>> GetSCRefList(SCRefListRequest request)
        {
            Result<List<SCRefListModel>> res = new Result<List<SCRefListModel>>();
            List<SCRefListModel> dataList = new List<SCRefListModel>();
            SCActivityItemFactory.GetInstance.GetItemSelect(request, dataList);
            //if (request.RefType == Enum.SCActivity.RefType.DiscountCoupon)
            //{
            //    //获取所有未删除的优惠券活动
            //    var coupons = PromotionCouponRep.GetList(x => x.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted && x.MallID == request.MallID).OrderByDescending(x => x.ID);

            //    #region 拼接结果集

            //    foreach (var item in coupons)
            //    {
            //        dataList.Add(new SCRefListModel()
            //        {
            //            RefID = item.ID,
            //            RefName = "[" + item.CouponCode + "]" + item.CouponName
            //        });
            //    }

            //    #endregion
            //}
            //else if (request.RefType == Enum.SCActivity.RefType.SecKill)
            //{
            //    //获取当前生效中、即将上线的秒杀活动（上下线的都需要获取）
            //    var seckills = SeckillRep.GetList(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted
            //    && x.MallID == request.MallID && x.EndTime > DateTime.Now).OrderByDescending(x => x.ID);
            //    #region 拼接结果集

            //    foreach (var item in seckills)
            //    {
            //        dataList.Add(new SCRefListModel()
            //        {
            //            RefID = item.ID,
            //            RefName = (item.IsOnline ? "[上线中]" : "[未上线]") + item.Name
            //        });
            //    }

            //    #endregion
            //}
            //else if (request.RefType == Enum.SCActivity.RefType.Group)
            //{
            //    //获取当前生效中、即将上线的拼团活动（上下线的都需要获取）
            //    var gaList = GroupActivityRep.GetList(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted
            //    && x.MallID == request.MallID && x.ETime > DateTime.Now).OrderByDescending(x => x.ID);
            //    #region 拼接结果集

            //    foreach (var item in gaList)
            //    {
            //        dataList.Add(new SCRefListModel()
            //        {
            //            RefID = item.ID,
            //            RefName = (item.IsOnLine ? "[上线中]" : "[未上线]") + item.Name
            //        });
            //    }

            //    #endregion
            //}
            //else if(request.RefType == Enum.SCActivity.RefType.MoneyOff)
            //{
            //    //获取当前生效中、即将上线的拼团活动（上下线的都需要获取）
            //    var moneyOffList = MoneyOffRep.GetList(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted
            //    && x.MallID == request.MallID && x.EndTime > DateTime.Now).OrderByDescending(x => x.ID);

            //    #region 拼接结果集

            //    foreach (var item in moneyOffList)
            //    {
            //        dataList.Add(new SCRefListModel()
            //        {
            //            RefID = item.ID,
            //            RefName = (item.IsOnline ? "[上线中]" : "[未上线]") + item.Name
            //        });
            //    }

            //    #endregion
            //}
            res.Data = dataList;
            return res;
        }

        /// <summary>
        /// 查询补差优惠项对应活动的商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<SCRefShopResponse> GetRefShopList(SCRefShopRequest request)
        {
            Result<SCRefShopResponse> res = new Result<SCRefShopResponse>() { Data = new SCRefShopResponse() };
            List<SCRefShopMobel> scRefShopList = new List<SCRefShopMobel>();
            List<SCRefSkuModel> scRefSkuList = new List<SCRefSkuModel>();

            #region 获取已经设置过的商户、商品配置比例

            var scActivity = SCActivityRep.Get(request.ID);

            var SCShopRateList = new List<SCShopRate>();
            var SCSkuRateList = new List<SCSkuRate>();
            if (scActivity != null && scActivity.RefType == request.RefType && scActivity.RefID == request.RefID)
            {
                SCShopRateList = scActivity.SCShopRateList;
                SCSkuRateList = scActivity.SCSkuRateList;
            }
            var SCShopRateDic = SCShopRateList.ToDictionary(x => x.ID);//.GroupBy(x => x.ID).ToDictionary(x=>x.Key);
            var SCSkuRateDic = SCSkuRateList.ToDictionary(x => x.PropertyValueIds);
            #endregion
            SCActivityItemFactory.GetInstance.GetRefItemList(request, SCShopRateDic, SCSkuRateDic, scRefShopList, scRefSkuList);
            //if (request.RefType == Enum.SCActivity.RefType.DiscountCoupon)
            //{
            //    var coupon = PromotionCouponRep.Get(x => x.MallID == request.MallID && x.ID == request.RefID);

            //    #region 获取该优惠券支持的所有商户

            //    var getCouponRuleInList = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>();
            //    getCouponRuleInList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In
            //    {
            //        CVRID = coupon.CouponID
            //    });
            //    var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam { GetCouponRuleInList = getCouponRuleInList });
            //    if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            //    {
            //        if (couponResponse.Data.GetCouponRuleOutList != null && couponResponse.Data.GetCouponRuleOutList.Count > 0)
            //        {
            //            var m = couponResponse.Data.GetCouponRuleOutList.FirstOrDefault(x => x.ID == coupon.CouponID);

            //            if (m.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
            //            {
            //                //商场券TODO
            //                var shops = MallShopBusiness.GetInstance.GetShops(request.MallID);

            //                #region 拼接结果集

            //                foreach (var shop in shops.Data)
            //                {
            //                    var rate = request.DefaultRate;
            //                    if (shop.ID == BusinessConfig.VirtulShopID)
            //                    {
            //                        continue;//公共商品库商品不参与补差
            //                    }

            //                    if (SCShopRateDic.ContainsKey(shop.ID))
            //                    {
            //                        rate = SCShopRateDic[shop.ID].Rate;
            //                    }

            //                    scRefShopList.Add(new SCRefShopMobel()
            //                    {
            //                        ID = shop.ID,
            //                        Name = shop.Name,
            //                        Rate = rate
            //                    });
            //                }

            //                #endregion

            //            }
            //            else
            //            {
            //                #region 拼接结果集

            //                foreach (var shop in m.JoinShopList)
            //                {
            //                    var rate = request.DefaultRate;
            //                    if (SCShopRateDic.ContainsKey(shop.ID))
            //                    {
            //                        rate = SCShopRateDic[shop.ID].Rate;
            //                    }
            //                    scRefShopList.Add(new SCRefShopMobel()
            //                    {
            //                        ID = shop.ID,
            //                        Name = shop.Name,
            //                        Rate = rate
            //                    });
            //                }

            //                #endregion
            //            }
            //        }
            //    }

            //    #endregion

            //}
            //else if (request.RefType == Enum.SCActivity.RefType.SecKill)
            //{
            //    var secKill = SeckillRep.Get(x => x.MallID == request.MallID && x.ID==request.RefID);

            //    var propertyValueIdsList = secKill.Items.Select(x => x.PropertyValueIds).ToList();

            //    #region 获取商品规格、商户基础信息

            //    List<ShopInfoModel> shopList = new List<ShopInfoModel>();
            //    List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
            //    List<ProductSpec> specList = new List<ProductSpec>();
            //    List<ProductSpecExpenses> specExpList = new List<ProductSpecExpenses>();
            //    List<Photo> photoUrls = new List<Photo>();

            //    using (Repository.UnitOfWork work = new Repository.UnitOfWork())
            //    {
            //        //规格
            //        specList = work.ProductSpec.GetList(x => x.MallID == request.MallID 
            //        && propertyValueIdsList.Contains(x.PropertyValueIds)).ToList();

            //        //规格价格
            //        var specIds = specList.Select(x => x.ID).Distinct().ToList();
            //        specExpList = work.ProductSpecExpenses.GetList(x => x.MallID == request.MallID && specIds.Contains(x.ProductSpecID)).ToList();

            //        //商品属性
            //        var productIds = specList.Select(x => x.ProductID).Distinct().ToList();
            //        productPropertyValues = work.PropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status ==Mallcoo.Lib.Enum.Status.Normal).ToList();

            //        //商户信息
            //        var shopIds = specList.Select(x => x.ShopID).Distinct().ToList();
            //        Dictionary<long, List<long>> mallShopIdDic = new Dictionary<long, List<long>>();
            //        mallShopIdDic.Add(request.MallID, shopIds);
            //        shopList = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(mallShopIdDic);

            //        // 获取商品图片
            //        photoUrls = ProductBusiness.GetInstance.GetPhotoByPIDList(productIds, true,ShoppingMall.Enum.PhotoType.ProductPhoto);
            //    }

            //    #endregion

            //    #region 拼接结果集

            //    foreach (var item in secKill.Items)
            //    {
            //        var rate = request.DefaultRate;
            //        var isNew = true;
            //        #region 基础数据获取和校验

            //        var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
            //        if (spec == null)
            //        {
            //            continue;
            //        }

            //        var specExp = specExpList.FirstOrDefault(x => x.ProductID == spec.ProductID && x.ProductSpecID == spec.ID);
            //        if (specExp == null)
            //        {
            //            continue;
            //        }

            //        var shop = shopList.FirstOrDefault(x => x.ShopID == spec.ShopID);
            //        if(shop==null || shop.ShopID == BusinessConfig.VirtulShopID)
            //        { 
            //            continue;//公共商品库商品不参与补差
            //        }

            //        //图片
            //        string photoUrl = "";
            //        var firstPropertyId = Convert.ToInt64(spec.PropertyValueIds.Split(',').FirstOrDefault());
            //        var mappedPropertyValue = productPropertyValues.FirstOrDefault(x => x.ID == firstPropertyId);
            //        if (mappedPropertyValue != null && string.IsNullOrEmpty(mappedPropertyValue.ImgUrl) == false)
            //        {
            //            photoUrl = mappedPropertyValue.ImgUrl;
            //        }
            //        else
            //        {
            //            var photo = photoUrls.FirstOrDefault(t => t.RID == spec.ProductID);
            //            photoUrl = photo?.Url;
            //        }
            //        string photoFullUrl = string.IsNullOrEmpty(photoUrl) ? "" : ImageUtility.GetPhotoByUrl(photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling);

            //        if (SCSkuRateDic.ContainsKey(item.PropertyValueIds))
            //        {
            //            rate = SCSkuRateDic[item.PropertyValueIds].Rate;
            //            isNew = false;
            //        }

            //        #endregion

            //        SCRefSkuModel scRefSkuModel = new SCRefSkuModel() {
            //            ShopID = shop.ShopID,
            //            ShopName = shop.ShopName,
            //            ProductName = item.ProductName,
            //            ProductID = item.ProductID,
            //            PropertyValueIds = item.PropertyValueIds,
            //            PropertyValueNames = spec.PropertyValueNames,
            //            Rate = rate,
            //            SeckillPrice=item.SeckillPrice,
            //            SumPrice= specExp.SumPrice,
            //            Photo= photoFullUrl,
            //            IsNew =isNew,
            //        };

            //        scRefSkuList.Add(scRefSkuModel);
            //    }

            //    #endregion
            //}
            //else if (request.RefType == Enum.SCActivity.RefType.Group)
            //{
            //    var groupActivity = GroupActivityRep.Get(x => x.MallID == request.MallID && x.ID == request.RefID);

            //    var groupItemList = GroupItemsRep.GetList(x => x.GAID == request.RefID && x.Status==Mallcoo.Lib.Enum.Status.Normal);

            //    var groupItemIds = groupItemList.Select(x => x.ID).ToList();

            //    var groupLadderItemList = GLadderItemsRep.GetList(x => groupItemIds.Contains(x.GItemID));

            //    var propertyValueIdsList = groupItemList.Select(x => x.PropertyValueIds).ToList();
            //    var productIdList= groupItemList.Select(x => x.ItemID).Distinct().ToList();

            //    #region 获取商品规格、商户基础信息

            //    List<ShopInfoModel> shopList = new List<ShopInfoModel>();
            //    List<Product> productList = new List<Product>();
            //    List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
            //    List<ProductSpec> specList = new List<ProductSpec>();
            //    List<ProductSpecExpenses> specExpList = new List<ProductSpecExpenses>();
            //    List<Photo> photoUrls = new List<Photo>();

            //    using (Repository.UnitOfWork work = new Repository.UnitOfWork())
            //    {
            //        //商品
            //        productList = work.ProductRep.GetList(x => x.MallID == request.MallID && productIdList.Contains(x.ID)).ToList();

            //        //规格
            //        specList = work.ProductSpec.GetList(x => x.MallID == request.MallID
            //        && propertyValueIdsList.Contains(x.PropertyValueIds)).ToList();

            //        //规格价格
            //        var specIds = specList.Select(x => x.ID).Distinct().ToList();
            //        specExpList = work.ProductSpecExpenses.GetList(x => x.MallID == request.MallID && specIds.Contains(x.ProductSpecID)).ToList();

            //        //商品属性
            //        var productIds = specList.Select(x => x.ProductID).Distinct().ToList();
            //        productPropertyValues = work.PropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

            //        //商户信息
            //        var shopIds = specList.Select(x => x.ShopID).Distinct().ToList();
            //        Dictionary<long, List<long>> mallShopIdDic = new Dictionary<long, List<long>>();
            //        mallShopIdDic.Add(request.MallID, shopIds);
            //        shopList = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(mallShopIdDic);

            //        // 获取商品图片
            //        photoUrls = ProductBusiness.GetInstance.GetPhotoByPIDList(productIds, true, ShoppingMall.Enum.PhotoType.ProductPhoto);
            //    }

            //    #endregion

            //    #region 拼接结果集

            //    foreach (var gItem in groupItemList)
            //    {
            //        var rate = request.DefaultRate;
            //        var isNew = true;
            //        #region 基础数据获取和校验

            //        var product = productList.FirstOrDefault(x=>x.ID==gItem.ItemID);
            //        if (product == null)
            //        {
            //            continue;
            //        }

            //        var spec = specList.FirstOrDefault(x => x.PropertyValueIds == gItem.PropertyValueIds);
            //        if (spec == null)
            //        {
            //            continue;
            //        }

            //        var specExp = specExpList.FirstOrDefault(x => x.ProductID == spec.ProductID && x.ProductSpecID == spec.ID);
            //        if (specExp == null)
            //        {
            //            continue;
            //        }

            //        var shop = shopList.FirstOrDefault(x => x.ShopID == spec.ShopID);
            //        if (shop == null || shop.ShopID == BusinessConfig.VirtulShopID)
            //        {
            //            continue;//公共商品库商品不参与补差
            //        }

            //        var groupLadderItems = groupLadderItemList.Where(x => x.GItemID == gItem.ID).ToList();
            //        if (groupLadderItems.Count <= 0)
            //        {
            //            continue;
            //        }
            //        var groupPriceDesc = GetGroupPriceDesc(groupLadderItems);//拼团价格描述


            //        #region 图片

            //        string photoUrl = "";
            //        var firstPropertyId = Convert.ToInt64(spec.PropertyValueIds.Split(',').FirstOrDefault());
            //        var mappedPropertyValue = productPropertyValues.FirstOrDefault(x => x.ID == firstPropertyId);
            //        if (mappedPropertyValue != null && string.IsNullOrEmpty(mappedPropertyValue.ImgUrl) == false)
            //        {
            //            photoUrl = mappedPropertyValue.ImgUrl;
            //        }
            //        else
            //        {
            //            var photo = photoUrls.FirstOrDefault(t => t.RID == spec.ProductID);
            //            photoUrl = photo?.Url;
            //        }
            //        string photoFullUrl = string.IsNullOrEmpty(photoUrl) ? "" : ImageUtility.GetPhotoByUrl(photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling);

            //        if (SCSkuRateDic.ContainsKey(gItem.PropertyValueIds))
            //        {
            //            rate = SCSkuRateDic[gItem.PropertyValueIds].Rate;
            //            isNew = false;
            //        }

            //        #endregion

            //        #endregion

            //        SCRefSkuModel scRefSkuModel = new SCRefSkuModel()
            //        {
            //            ShopID = shop.ShopID,
            //            ShopName = shop.ShopName,
            //            ProductName = product.Name,
            //            ProductID = gItem.ItemID,
            //            PropertyValueIds = gItem.PropertyValueIds,
            //            PropertyValueNames = spec.PropertyValueNames,
            //            Rate = rate,
            //            SeckillPrice = 0,
            //            GroupPriceDesc= groupPriceDesc,
            //            SumPrice = specExp.SumPrice,
            //            Photo = photoFullUrl,
            //            IsNew = isNew,
            //        };

            //        scRefSkuList.Add(scRefSkuModel);
            //    }

            //    #endregion
            //}
            //else if(request.RefType == Enum.SCActivity.RefType.MoneyOff)
            //{
            //    GetMoneyOffRates(request, scRefSkuList, scRefShopList, SCShopRateDic, SCSkuRateDic);
            //}

            res.Data.SCRefShopList = scRefShopList.OrderByDescending(x => x.IsNew).ToList(); ;
            res.Data.SCRefSkuList = scRefSkuList.OrderByDescending(x => x.IsNew).ToList();
            return res;
        }

        /// <summary>
        /// 获取该满减活动支持的所有商户
        /// </summary>
        /// <param name="request"></param>
        /// <param name="scRefSkuList"></param>
        /// <param name="scRefShopList"></param>
        /// <param name="SCShopRateDic"></param>
        /// <param name="SCSkuRateDic"></param>
        private void GetMoneyOffRates(SCRefShopRequest request, List<SCRefSkuModel> scRefSkuList, List<SCRefShopMobel> scRefShopList, Dictionary<long, SCShopRate> SCShopRateDic, Dictionary<string, SCSkuRate> SCSkuRateDic)
        {
            var moneyOff = MoneyOffRep.Get(request.RefID);

            var isAllShop = moneyOff.MoneyOffDiscountList.Exists(x => x.JoinType == MoneyOffJoinType.AllShop);
            var partShop = moneyOff.MoneyOffDiscountList.Where(x => x.JoinType == MoneyOffJoinType.PartShop).ToList();
            var applyProduct = moneyOff.MoneyOffDiscountList.Where(x => x.JoinType == MoneyOffJoinType.ApplyProduct).ToList();

            if (isAllShop)
            {
                #region 参与商户类型：全部

                var allShops = MallShopBusiness.GetInstance.GetShopByMallID(request.MallID);

                #region 拼接结果集

                foreach (var shop in allShops)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    if (shop.ShopID == BusinessConfig.VirtulShopID)
                    {
                        continue;//公共商品库商品不参与补差
                    }

                    if (SCShopRateDic.ContainsKey(shop.ShopID))
                    {
                        rate = SCShopRateDic[shop.ShopID].Rate;
                        isNew = false;
                    }

                    scRefShopList.Add(new SCRefShopMobel()
                    {
                        ID = shop.ShopID,
                        Name = shop.ShopName,
                        Rate = rate,
                        IsNew = isNew
                    });
                }

                #endregion

                #endregion
            }
            if (partShop.Count > 0)
            {
                #region 参与商户类型：按业态/商户选择
                var partShopItems = new List<MoneyOffDiscountItem>();
                partShop.ForEach(x => partShopItems.AddRange(x.Items));

                #region 拼接结果集

                foreach (var shop in partShopItems)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    if (SCShopRateDic.ContainsKey(shop.ShopId))
                    {
                        rate = SCShopRateDic[shop.ShopId].Rate;
                        isNew = false;
                    }
                    scRefShopList.Add(new SCRefShopMobel()
                    {
                        ID = shop.ShopId,
                        Name = shop.ShopName,
                        Rate = rate,
                        IsNew = isNew
                    });
                }

                #endregion

                #endregion
            }
            if (applyProduct.Count > 0)
            {
                #region 参与商品，按sku选择
                var applyProductItems = new List<MoneyOffDiscountItem>();
                applyProduct.ForEach(x => applyProductItems.AddRange(x.Items));

                var propertyValueIdsList = applyProductItems.Select(x => x.PropertyValueIds).ToList();
                var productIdList = applyProductItems.Select(x => x.ProductId).ToList();
                #region 获取商品规格、商户基础信息

                List<ShopInfoModel> shopList = new List<ShopInfoModel>();
                List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
                List<Product> productList = new List<Product>();
                List<ProductSpec> specList = new List<ProductSpec>();
                List<ProductSpecExpenses> specExpList = new List<ProductSpecExpenses>();
                List<Photo> photoUrls = new List<Photo>();

                using (Repository.UnitOfWork work = new Repository.UnitOfWork())
                {
                    //商品
                    productList = work.ProductRep.GetList(x => x.MallID == request.MallID && productIdList.Contains(x.ID)).ToList();

                    //规格
                    specList = work.ProductSpec.GetList(x => x.MallID == request.MallID
                    && propertyValueIdsList.Contains(x.PropertyValueIds) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

                    //规格价格
                    var specIds = specList.Select(x => x.ID).Distinct().ToList();
                    specExpList = work.ProductSpecExpenses.GetListBySpecIDs(request.MallID,specIds).ToList();

                    //商品属性
                    var productIds = specList.Select(x => x.ProductID).Distinct().ToList();
                    productPropertyValues = work.PropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

                    //商户信息
                    var shopIds = specList.Select(x => x.ShopID).Distinct().ToList();
                    Dictionary<long, List<long>> mallShopIdDic = new Dictionary<long, List<long>>();
                    mallShopIdDic.Add(request.MallID, shopIds);
                    shopList = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(mallShopIdDic);

                    // 获取商品图片
                    photoUrls = ProductBusiness.GetInstance.GetPhotoByPIDList(productIds, true, ShoppingMall.Enum.PhotoType.ProductPhoto);
                }

                #endregion

                #region 拼接结果集

                foreach (var item in applyProductItems)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    #region 基础数据获取和校验

                    var product = productList.FirstOrDefault(x => x.ID == item.ProductId);
                    if (product == null)
                    {
                        continue;
                    }

                    var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
                    if (spec == null)
                    {
                        continue;
                    }

                    var specExp = specExpList.FirstOrDefault(x => x.ProductID == spec.ProductID && x.ProductSpecID == spec.ID);
                    if (specExp == null)
                    {
                        continue;
                    }

                    var shop = shopList.FirstOrDefault(x => x.ShopID == spec.ShopID);
                    if (shop == null || shop.ShopID == BusinessConfig.VirtulShopID)
                    {
                        continue;//公共商品库商品不参与补差
                    }

                    //图片
                    string photoUrl = "";
                    var firstPropertyId = Convert.ToInt64(spec.PropertyValueIds.Split(',').FirstOrDefault());
                    var mappedPropertyValue = productPropertyValues.FirstOrDefault(x => x.ID == firstPropertyId);
                    if (mappedPropertyValue != null && string.IsNullOrEmpty(mappedPropertyValue.ImgUrl) == false)
                    {
                        photoUrl = mappedPropertyValue.ImgUrl;
                    }
                    else
                    {
                        var photo = photoUrls.FirstOrDefault(t => t.RID == spec.ProductID);
                        photoUrl = photo?.Url;
                    }
                    string photoFullUrl = string.IsNullOrEmpty(photoUrl) ? "" : ImageUtility.GetPhotoByUrl(photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling);

                    if (SCSkuRateDic.ContainsKey(item.PropertyValueIds))
                    {
                        rate = SCSkuRateDic[item.PropertyValueIds].Rate;
                        isNew = false;
                    }

                    #endregion

                    SCRefSkuModel scRefSkuModel = new SCRefSkuModel()
                    {
                        ShopID = shop.ShopID,
                        ShopName = shop.ShopName,
                        ProductName = product.Name,
                        ProductID = spec.ProductID,
                        PropertyValueIds = item.PropertyValueIds,
                        PropertyValueNames = spec.PropertyValueNames,
                        Rate = rate,
                        SumPrice = specExp.SumPrice,
                        Photo = photoFullUrl,
                        IsNew = isNew,
                    };

                    scRefSkuList.Add(scRefSkuModel);
                }

                #endregion
                #endregion

            }
        }




        /// <summary>
        /// 获取拼团价格描述
        /// </summary>
        /// <param name="gLadderItems"></param>
        /// <returns></returns>
        private string GetGroupPriceDesc(List<GroupLadderItems> gLadderItems)
        {
            string groupPriceDesc = "";//拼团价格描述
            //如果是普通拼团，且存在拼主价，则返回"拼团价10元，拼主价8元"
            //如果是阶梯拼团，则按阶梯顺序返回，如"第一阶梯：拼团价10元，拼主价8元；第二阶梯：拼团价7元，拼主价6元；第三阶梯：拼团价5元，拼主价4元"

            var gLadderItemsDic = gLadderItems.GroupBy(x => x.GLadderID).OrderBy(x => x.Key).ToList();

            if (gLadderItemsDic.Count() > 1)
            {
                int index = 1;
                foreach (var glItems in gLadderItemsDic)
                {

                    if (index != 1)
                    {
                        groupPriceDesc += "<br>";
                    }
                    groupPriceDesc += "第" + index + "阶梯：拼团价" + glItems.FirstOrDefault(x => x.GLItemType == Enum.GLItemType.GroupPrice).GroupPrice;
                    if (glItems.Any(x => x.GLItemType == Enum.GLItemType.LearderPrice))
                    {
                        groupPriceDesc += "，拼主价" + glItems.FirstOrDefault(x => x.GLItemType == Enum.GLItemType.LearderPrice).GroupPrice;
                    }
                    index++;
                }
            }
            else
            {
                var groupPrice = gLadderItemsDic.FirstOrDefault().FirstOrDefault(x => x.GLItemType == Enum.GLItemType.GroupPrice).GroupPrice;

                groupPriceDesc = "拼团价" + groupPrice;

                if (gLadderItemsDic.FirstOrDefault().Any(x => x.GLItemType == Enum.GLItemType.LearderPrice))
                {
                    groupPriceDesc += "，拼主价" + gLadderItemsDic.FirstOrDefault().FirstOrDefault(x => x.GLItemType == Enum.GLItemType.LearderPrice).GroupPrice;
                }
            }

            return groupPriceDesc;

        }

        /// <summary>
        /// 保存
        /// </summary>
        public Result<SCActivity> Save(SCActivity entity)
        {
            var result = new Result<SCActivity>();
            try
            {
                #region 验证

                if (entity.RefID <= 0)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "请选择补差优惠项";
                    return result;
                }

                if (entity.ActivityEndTime <= entity.ActivityStartTime)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "活动时间有误";
                    return result;
                }
                if (entity.SCRateType == Enum.SCActivity.SCRateType.None)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "请选择补差类型";
                    return result;
                }

                if (entity.SCRateType == Enum.SCActivity.SCRateType.ByMall && (entity.SCMallRate < 0 || entity.SCMallRate > 100))
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "统一配置的补差比例应该在0-100之间";
                    return result;
                }
                if (entity.SCRateType == Enum.SCActivity.SCRateType.ByShop)
                {
                    foreach (var item in entity.SCShopRateList)
                    {
                        if (item.Rate < 0 || item.Rate > 100)
                        {
                            result.Code = CodeEnum.ParamError;
                            result.Message = "配置的补差比例应该在0-100之间";
                            return result;
                        }
                    }
                }

                if (entity.SCRateType == Enum.SCActivity.SCRateType.BySku)
                {
                    foreach (var item in entity.SCSkuRateList)
                    {
                        if (item.Rate < 0 || item.Rate > 100)
                        {
                            result.Code = CodeEnum.ParamError;
                            result.Message = "配置的补差比例应该在0-100之间";
                            return result;
                        }
                    }
                }

                // 验让是否存在相同时段，同Ref的补差活动
                var dupRefs = SCActivityRep.GetDuplicateActivity(entity.ID, entity.MallID, entity.RefType, entity.RefID, entity.ActivityStartTime, entity.ActivityEndTime);
                if (dupRefs.Count > 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "存在相同时段的补差活动配置";
                    return result;
                }

                #endregion

                if (entity.ID > 0)
                {
                    // 修改
                    SCActivityRep.UpdateEntity(entity);
                }
                else
                {
                    // 新增
                    SCActivityRep.InsertOne(entity);
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            result.Data = entity;
            return result;
        }

        /// <summary>
        /// 补差上线
        /// </summary>
        public Result Online(SCActivityOnlineRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = SCActivityRep.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 已上线直接返回
                if (entity.IsOnline)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                // 上线
                SCActivityRep.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline == false,
                     u => u.Set(x => x.IsOnline, true)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );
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
        /// 补差下线
        /// </summary>
        public Result Offline(SCActivityOfflineRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = SCActivityRep.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 已下线直接返回
                if (!entity.IsOnline)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                // 下线
                SCActivityRep.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline == true,
                     u => u.Set(x => x.IsOnline, false)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );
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
        /// 删除
        /// </summary>
        public Result Delete(SCActivityDeleteRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;

                // 删除，注意只有已下线才能删除
                SCActivityRep.FindOneAndUpdate(x => x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline == false,
                     u => u.Set(x => x.Status, Mallcoo.Lib.Enum.Status.Deleted)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        #endregion

        /// <summary>
        /// 补差导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> Export(SCActivityRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.SCList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/scactivity/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetList(request).Count;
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

                var searchResult = this.GetList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取订数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcelFactory(request.RefType, searchResult.Data, tempFilePath, fileName);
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

        private void ToExcelFactory(RefType refType, List<SCActivityModel> data, string tempFilePath, string fileName)
        {
            switch (refType)
            {
                case RefType.None:
                    return;
                case RefType.DiscountCoupon:
                    new ExcelUtils<SCCouponExcelModel>().SetHeader().SetRows(GetCouponExcelData(data, tempFilePath, fileName)).WriteToFile(tempFilePath, fileName);
                    break;
                case RefType.SecKill:
                    new ExcelUtils<SCSeckillExcelModel>().SetHeader().SetRows(GetSeckillExcelData(data, tempFilePath, fileName)).WriteToFile(tempFilePath, fileName);
                    break;
                case RefType.MoneyOff:
                    new ExcelUtils<SCMoneyOffExcelModel>().SetHeader().SetRows(GetMoneyOffExcelData(data, tempFilePath, fileName)).WriteToFile(tempFilePath, fileName);
                    break;
                case RefType.Group:
                    new ExcelUtils<SCGroupExcelModel>().SetHeader().SetRows(GetGroupExcelData(data, tempFilePath, fileName)).WriteToFile(tempFilePath, fileName);
                    break;
                case RefType.Medal:
                    new ExcelUtils<SCMedalExcelModel>().SetHeader().SetRows(GetMedalExcelData(data, tempFilePath, fileName)).WriteToFile(tempFilePath, fileName);
                    break;
                default:
                    return;
            }

        }


        /// <summary>
        /// 优惠券
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private List<SCCouponExcelModel> GetCouponExcelData(List<SCActivityModel> data, string tempFilePath, string fileName)
        {
            var table = new List<SCCouponExcelModel>();
            foreach (var item in data)
            {
                var row = new SCCouponExcelModel();
                row.Status = item.IsOnline ? "已上线" : "已下线";
                row.CouponName = item.SCDiscountCouponModel.CouponName;
                row.CouponCode = item.SCDiscountCouponModel.CouponCode;
                row.CouponType = item.SCDiscountCouponModel.CouponType.GetDescription();
                row.ActivityDate = item.ActivityStartTime.ToString("yyyy-MM-dd") + "至" + item.ActivityEndTime.ToString("yyyy-MM-dd");
                table.Add(row);
            }
            return table;
        }


        /// <summary>
        /// 秒杀
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private List<SCSeckillExcelModel> GetSeckillExcelData(List<SCActivityModel> data, string tempFilePath, string fileName)
        {
            var table = new List<SCSeckillExcelModel>();
            foreach (var item in data)
            {
                var row = new SCSeckillExcelModel();
                row.Status = item.IsOnline ? "已上线" : "已下线";
                row.Name = item.SCSecKillModel.Name;
                row.SeckillDate = item.SCSecKillModel.BeginTime.ToString("yyy-MM-dd HH:mm:ss") + "至" + item.SCSecKillModel.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                row.ActivityDate = item.ActivityStartTime.ToString("yyyy-MM-dd") + "至" + item.ActivityEndTime.ToString("yyyy-MM-dd");
                table.Add(row);
            }
            return table;
        }

        /// <summary>
        /// 拼团
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private List<SCGroupExcelModel> GetGroupExcelData(List<SCActivityModel> data, string tempFilePath, string fileName)
        {
            var table = new List<SCGroupExcelModel>();
            foreach (var item in data)
            {
                var row = new SCGroupExcelModel();
                row.Status = item.IsOnline ? "已上线" : "已下线";
                row.Name = item.SCGroupModel.Name;
                row.GroupDate = item.SCGroupModel.STime.ToString("yyy-MM-dd HH:mm:ss") + "至" + item.SCGroupModel.ETime.ToString("yyyy-MM-dd HH:mm:ss");
                row.ActivityDate = item.ActivityStartTime.ToString("yyyy-MM-dd") + "至" + item.ActivityEndTime.ToString("yyyy-MM-dd");
                table.Add(row);
            }
            return table;
        }

        /// <summary>
        /// 满减
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private List<SCMoneyOffExcelModel> GetMoneyOffExcelData(List<SCActivityModel> data, string tempFilePath, string fileName)
        {
            var table = new List<SCMoneyOffExcelModel>();
            foreach (var item in data)
            {
                var row = new SCMoneyOffExcelModel();
                row.Status = item.IsOnline ? "已上线" : "已下线";
                row.Name = item.SCMoneyOffModel.Name;
                row.MoneyOffDate = item.SCMoneyOffModel.BeginTime.ToString("yyy-MM-dd HH:mm:ss") + "至" + item.SCMoneyOffModel.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                row.ActivityDate = item.ActivityStartTime.ToString("yyyy-MM-dd") + "至" + item.ActivityEndTime.ToString("yyyy-MM-dd");
                table.Add(row);
            }
            return table;
        }

        /// <summary>
        /// 勋章
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private List<SCMedalExcelModel> GetMedalExcelData(List<SCActivityModel> data, string tempFilePath, string fileName)
        {
            var table = new List<SCMedalExcelModel>();
            foreach (var item in data)
            {
                var row = new SCMedalExcelModel();
                row.Status = item.IsOnline ? "已上线" : "已下线";
                row.Name = item.SCMedalModel.Name;
                row.MedalDate = item.SCMedalModel.BeginTime.ToString("yyy-MM-dd HH:mm:ss") + "至" + item.SCMedalModel.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                row.ActivityDate = item.ActivityStartTime.ToString("yyyy-MM-dd") + "至" + item.ActivityEndTime.ToString("yyyy-MM-dd");
                table.Add(row);
            }
            return table;
        }
    }
}
