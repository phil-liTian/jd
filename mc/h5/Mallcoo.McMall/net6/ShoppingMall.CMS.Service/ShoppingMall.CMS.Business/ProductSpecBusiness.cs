using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.DouYin;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商品规格
    /// </summary>
    public class ProductSpecBusiness
    {
        #region GetInstance

        private static Lazy<ProductSpecBusiness> _instance = new Lazy<ProductSpecBusiness>(() => new ProductSpecBusiness());
        public static ProductSpecBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        private ProductSpecBusiness()
        {

        }

        #region 仓储

        /// <summary>
        /// 规格券绑定关系仓储
        /// </summary>
        private SpecCouponRepository SpecCouponRep => RepositoryContainer.Resolve<SpecCouponRepository>();

        /// <summary>
        /// 抖音商品同步任务
        /// </summary>
        private DYProductTaskRepository dYProductOnSaleTaskRep => RepositoryContainer.Resolve<DYProductTaskRepository>();
        #endregion

        #region 增加、修改

        ///// <summary>
        ///// 实体
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result<List<ProductSpec>> AddEntity(List<ProductSpec> entityList)
        //{
        //    var result = new Result<List<ProductSpec>>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            foreach (var item in entityList)
        //            {
        //                work.ProductSpec.Insert(item);
        //            }
        //            work.Save();
        //            result.Data = entityList;

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    return result;
        //}

        ///// <summary>
        ///// 修改
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result<List<ProductSpec>> UpdateEntity(List<ProductSpec> entityList, out List<ProductSpec> entityList1)
        //{
        //    var result = new Result<List<ProductSpec>>();
        //    List<ProductSpec> returnRes = new List<ProductSpec>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            var specModel = entityList.Count > 0 ? entityList.FirstOrDefault<ProductSpec>() : null;
        //            if (specModel != null)
        //            {
        //                //List<long> ids = new List<long>();
        //                //首先查询数据库中数据与传递过来数据比对
        //                List<ProductSpec> specList = work.ProductSpec.GetListByProductID(specModel.ProductID).ToList();
        //                entityList1 = specList;
        //                foreach (var item in specList)
        //                {
        //                    var specEntity = entityList.Find(x => x.ID == item.ID);
        //                    if (specEntity == null)
        //                    {
        //                        item.Status = Status.Deleted;
        //                        //ids.Add(item.ID);
        //                        work.ProductSpec.Update(item);
        //                    }
        //                }

        //                foreach (var item in entityList)
        //                {
        //                    if (item.ID <= 0)
        //                    {
        //                        work.ProductSpec.Insert(item);
        //                        returnRes.Add(item);
        //                    }
        //                    else
        //                    {
        //                        ProductSpec model = specList.Find(x => x.ID == item.ID);
        //                        if (model != null)
        //                        {
        //                            model.Code = item.Code;
        //                            model.IsDefault = item.IsDefault;
        //                            model.MallID = item.MallID;
        //                            model.ProductID = item.ProductID;
        //                            model.PropertyIds = item.PropertyIds;
        //                            model.BasePropertyIds = item.BasePropertyIds;
        //                            model.BasePropertyValueIds = item.BasePropertyValueIds;
        //                            model.PropertyNames = item.PropertyNames;
        //                            model.PropertyValueIds = item.PropertyValueIds;
        //                            model.PropertyValueNames = item.PropertyValueNames;
        //                            //model.SaleCount = item.SaleCount;
        //                            model.ShopID = item.ShopID;
        //                            model.Status = item.Status;
        //                            model.StoreCount = item.StoreCount;
        //                            model.UpdateTime = item.UpdateTime;
        //                            model.Updator = item.Updator;
        //                            model.UpdatorID = item.UpdatorID;

        //                            work.ProductSpec.Update(model);
        //                            returnRes.Add(item);
        //                        }
        //                        else
        //                        {
        //                            work.ProductSpec.Insert(item);
        //                            returnRes.Add(item);
        //                        }
        //                    }
        //                }
        //                work.Save();
        //                result.Data = returnRes;
        //            }
        //            else
        //            {
        //                result.Message = "传递参数错误";
        //                result.Code = CodeEnum.Error;
        //            }
        //        }
        //        entityList1 = returnRes;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //        entityList1 = returnRes;
        //    }

        //    return result;
        //}


        #endregion

        /// <summary>
        /// 根据商场ID与商品ID查询规格信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="productid"></param>
        /// <returns></returns>
        public List<ProductSpec> GetSpecByMallIDAProductID(long shopID, long productid)
        {
            var result = new List<ProductSpec>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    result = work.ProductSpec.GetList(x => x.ShopID == shopID && x.ProductID == productid && x.Status == Status.Normal).ToList();
                }
            }
            catch
            {
            }
            return result;
        }

        /// <summary>
        /// 修改公共商品库库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storeCount">  正数表示新增库存 负数表示扣减库存</param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdateStoreCount(long id, int storeCount, long mallId, CMSUserSModel user, long groupId=0)
        {
            var result = new Result();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    // 数据校验 只有在减库粗的时候校验
                    var productSpecList = work.ProductSpec.GetList(x => x.ID == id).ToList();
                    if (productSpecList.Count != 1)
                    {
                        throw new Exception("数据异常");
                    }

                    ProductSpec productSpec = productSpecList[0];
                    if (productSpec.StoreCount + storeCount < 0)
                    {
                        throw new Exception("库存不能小于0,请刷新页面重新操作");
                    }

                    var product = work.ProductRep.Get(x => x.ID == productSpec.ProductID && mallId == x.MallID);
                    if (product == null )
                    {
                        throw new Exception("数据异常");
                    }
                    if (product.GroupID != groupId) {
                        throw new Exception("数据异常");
                    }
                    ProductCouponType productCouponType = ProductCouponType.MallCoupon;
                    List<SpecCoupon> specCoupons = new List<SpecCoupon>();

                    //电子券数据获取和校验
                    var _tuple = CheckCouponData(product, productSpec, storeCount,specCoupons);
                    productCouponType = _tuple.Item1;
                    specCoupons = _tuple.Item2;
                    //记录当前修改sku isSale值
                    bool isSale = productSpec.IsSale;
                    
                    //先让spec不可以售卖
                    work.ProductSpec.UpdateSec(productSpec.ID, false);

                    //先扣库存
                    var isOk = work.ProductSpec.UpdateInventory(storeCount, product.ID, productSpec.ID);
                    if (!isOk)
                    {
                        throw new Exception("库存更新失败");
                    }

                    //电子券商品修改库存时，需要重新投放
                    if (product.ProductPrepaidType == Enum.ProductPrepaidType.Coupon)
                    {
                        var deliveryChannel= work.ProductDeliveryChannels.Get(x => x.ProductID == product.ID&&x.Status==Status.Normal)??new ProductDeliveryChannels();
                        var putInCouponResult = ProductCouponBusiness.GetInstance.UpdatePutInCoupon(user.ID, user.Name, product.MallID, product.ShopID, productCouponType, specCoupons, deliveryChannel.ChannelType==DeliveryChannelType.TiktokApplet?DeliveryChannelType.TiktokApplet:0);
                        if (putInCouponResult.Code != CodeEnum.Success)
                        {
                            //库存回滚
                            work.ProductSpec.UpdateInventory(-storeCount, product.ID, productSpec.ID);

                            //还原spec的isSale值
                            work.ProductSpec.UpdateSec(productSpec.ID, isSale);
                            throw new Exception(putInCouponResult.Message);
                        }
                        //更新specCouponList
                        foreach (var specCoupon in specCoupons)
                        {
                            SpecCouponRep.UpdateOne(x => x.ID == specCoupon.ID, u => u
                                .Set(x => x.StoreCount, specCoupon.StoreCount));
                        }
                    }

                    //还原spec的isSale值
                    work.ProductSpec.UpdateSec(productSpec.ID, isSale);

                    if (product.OnSaleStatus == OnSaleStatus.OnSale) {
                        dYProductOnSaleTaskRep.Insert(new Entity.Tiktok.TiktokProductTask(product.MallID, product.ID, user.ID, user.Name,2));
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 电子券数据获取和校验
        /// </summary>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="storeCount"></param>
        private Tuple<ProductCouponType,List<SpecCoupon>> CheckCouponData(Product product, ProductSpec productSpec, int storeCount,List<SpecCoupon> specCoupons)
        {
            //如不是电子券 直接返回
            if (product.ProductPrepaidType != ProductPrepaidType.Coupon) {
                return new Tuple<ProductCouponType, List<SpecCoupon>>(ProductCouponType.None,specCoupons);
            }
            if (product.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                specCoupons = SpecCouponRep.GetList(x => x.ProductID == productSpec.ProductID && x.SpecID == productSpec.ID && x.Status == Mc.Mall.Enum.Status.Normal);
                foreach (var specCoupon in specCoupons)
                {
                    specCoupon.StoreCount = storeCount;
                }

            }

            ProductCouponType productCouponType = ProductCouponType.MallCoupon;
            var shopConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(product.MallID, product.ShopID);
            if (specCoupons.Count > 0)
            {
                productCouponType = specCoupons.FirstOrDefault().ProductCouponType;
                if ((productCouponType == ProductCouponType.MallCoupon || productCouponType == ProductCouponType.None) && shopConfig.Data.IsMallShop == false)
                {
                    throw new Exception("商户已转变为普通商户，不再支持编辑商场券绑定的商品");
                }
                if (productCouponType == ProductCouponType.ShopCoupon && shopConfig.Data.IsMallShop)
                {
                    throw new Exception("商户已转变为商场自营商户，不再支持编辑商家券绑定的商品");
                }
            }
            else
            {
                productCouponType = shopConfig.Data.IsMallShop ? ProductCouponType.MallCoupon : ProductCouponType.ShopCoupon;
            }

            return new Tuple<ProductCouponType, List<SpecCoupon>>(productCouponType,specCoupons);

        }

        /// <summary>
        /// 根据商品ID
        /// </summary>
        /// <param name="productid"></param>
        /// <returns></returns>
        public List<ProductSpecExpenses> GetSpecExpByMallIDAProductID(long productid)
        {
            var result = new List<ProductSpecExpenses>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    result = work.ProductSpecExpenses.GetList(x => x.ProductID == productid && x.Status == Status.Normal).ToList();
                }
            }
            catch
            {
            }
            return result;
        }

        /// <summary>
        /// 根据商场ID与商品ID查询商品相关信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="productid"></param>
        /// <returns></returns>
        //public ShopProductModel GetProductInterfix(long mallid, long productid)
        //{
        //    var model = new ShopProductModel();
        //    try
        //    {
        //        //商品规格信息
        //        model.Spec = GetSpecByMallIDAProductID(mallid, productid);
        //        //商品规格计费信息
        //        model.SpecExpenses = GetSpecExpByMallIDAProductID(productid);
        //    }
        //    catch
        //    {

        //    }
        //    return model;
        //}

        /// <summary>
        /// 获取商品规格信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <param name="skuIds"></param>
        /// <returns></returns>
        public List<ProductSpec> GetSpecList(long mallId, List<long> productIds, List<string> skuIds)
        {
            using (UnitOfWork work=new UnitOfWork())
            {
                return work.ProductSpec.GetList(x=>x.MallID==mallId && productIds.Contains(x.ProductID)&& skuIds.Contains(x.PropertyValueIds) && x.Status == Status.Normal).ToList();
            }
        }
    }
}
