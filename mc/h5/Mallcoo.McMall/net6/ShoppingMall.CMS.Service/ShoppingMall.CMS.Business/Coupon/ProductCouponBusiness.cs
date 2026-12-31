using Mc.Mall.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Web.Util;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 用户商品支持售卖电子券的业务层
    /// </summary>
    public class ProductCouponBusiness
    {
        #region GetInstance

        private static Lazy<ProductCouponBusiness> _instance = new Lazy<ProductCouponBusiness>(() => new ProductCouponBusiness());
        public static ProductCouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        CouponOrderDetailRepository CODetailRepo
        {
            get { return RepositoryContainer.Resolve<CouponOrderDetailRepository>(); }
        }

        /// <summary>
        /// 券规格绑定关系 仓储
        /// </summary>
        SpecCouponRepository SpecCouponRep
        {
            get { return RepositoryContainer.Resolve<SpecCouponRepository>(); }
        }

        #endregion


        #region 券投放相关操作

        /// <summary>
        /// 新增投放
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="productCouponType"></param>
        /// <param name="specCouponList"></param>
        /// <returns></returns>
        public Result AddPutInCoupon(long userId, string userName,long mallID,long shopID, ProductCouponType productCouponType, List<SpecCoupon> specCouponList, DeliveryChannelType deliveryChannelType)
        {
            Result result = new Result();
            var putInParams = new List<PutInCouponEntity>() ;
            foreach (var specCoupon in specCouponList)
            {
                specCoupon.PutInChannelID = deliveryChannelType == DeliveryChannelType.TiktokApplet ? DataDict.Coupon_Channel_Tiktok : DataDict.Coupon_Channel_Shopping;
                var putInParam = new PutInCouponEntity
                {
                    ID = 0,
                    CardVoucherRuleID = specCoupon.CVRID,
                    Type = (Mc.CouponCenter.Enum.CardVoucherType)specCoupon.Type,
                    PutInChannelID = specCoupon.PutInChannelID,
                    StoreCount = specCoupon.StoreCount,

                    IsEPMaxGetInfinite = true,//是否开启每人无限领取
                    IsEDMaxGetInfinite = true,//是否开启每日无限领取
                    IsEPEDMaxGetInfinite = true,//否开启每人每日无限领取
                    ThirdPartyID = specCoupon.ProductID,//商品ID，作为一级ID
                    ThirdPartyName = specCoupon.ProductID.ToString(),//商品ID
                    ThirdPartyItemID = specCoupon.SpecID + "_" + specCoupon.CVRID,//规格ID+CVRID，作为二级ID
                };

                putInParams.Add(putInParam);
            }

            var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
            {
                AddPutInCoupon = putInParams,

                MallID = mallID,
                ShopID= productCouponType == ProductCouponType.ShopCoupon ? shopID : 0,
                UserID = userId,
                UserName = userName,

            });
            if (response.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                foreach (var specCoupon in specCouponList)
                {
                    ///ThirdPartyID+ThirdPartyItemID作为key值
                    var key = specCoupon.ProductID + "" + specCoupon.SpecID + "_" + specCoupon.CVRID;
                    var itemResult = response.Data.ItemResult[key];

                    specCoupon.PutInID = itemResult.PutInID;
                }
            }
            else
            {
                result.Code = CodeEnum.Error;
                result.Message = response.Message;
            }

            return result;
        }

        /// <summary>
        /// 更新投放
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="mallID"></param>
        /// <param name="specCouponList"></param>
        /// <returns></returns>
        public Result UpdatePutInCoupon(long userId, string userName, long mallID, long shopID, ProductCouponType productCouponType, List<SpecCoupon> specCouponList, DeliveryChannelType deliveryChannelType)
        {
            Result result = new Result();
          
            var putInParamsToDelete = new List<PutInCouponEntity>();
            var putInParamsToUpdate = new List<PutInCouponEntity>();
            var putInParamsToAdd = new List<PutInCouponEntity>();
            foreach (var specCoupon in specCouponList)
            {
                if (specCoupon.PutInID > 0 && specCoupon.Status == Status.Deleted )
                {
                    #region 删除投放
                    var putInParam = new PutInCouponEntity
                    {
                        ID = specCoupon.PutInID,
                        CardVoucherRuleID = specCoupon.CVRID,
                        ThirdPartyID = specCoupon.ProductID,//商品ID，作为一级ID
                        ThirdPartyName = specCoupon.ProductID.ToString(),//商品ID
                        ThirdPartyItemID = specCoupon.SpecID + "_" + specCoupon.CVRID,//规格ID+CVRID，作为二级ID
                    };

                    putInParamsToDelete.Add(putInParam);

                    #endregion

                }
                else if (specCoupon.PutInID > 0 && specCoupon.StoreCount != 0)
                {
                    #region 更新投放

                    var putInParam = new PutInCouponEntity
                    {
                        ID = specCoupon.PutInID,
                        CardVoucherRuleID = specCoupon.CVRID,
                        StoreCount = specCoupon.StoreCount,
                        
                        Type = (Mc.CouponCenter.Enum.CardVoucherType)specCoupon.Type,
                        PutInChannelID = specCoupon.PutInChannelID==0?DataDict.Coupon_Channel_Shopping:specCoupon.PutInChannelID,
                        IsEPMaxGetInfinite = true,//是否开启每人无限领取
                        IsEDMaxGetInfinite = true,//是否开启每日无限领取
                        IsEPEDMaxGetInfinite = true,//否开启每人每日无限领取
                        ThirdPartyID = specCoupon.ProductID,//商品ID，作为一级ID
                        ThirdPartyName = specCoupon.ProductID.ToString(),//商品ID
                        ThirdPartyItemID = specCoupon.SpecID + "_" + specCoupon.CVRID,//规格ID+CVRID，作为二级ID
                    };

                    putInParamsToUpdate.Add(putInParam);

                    #endregion
                }
                else if (specCoupon.PutInID == 0 && specCoupon.StoreCount > 0)
                {
                    #region 新增投放
                    specCoupon.PutInChannelID = deliveryChannelType == DeliveryChannelType.TiktokApplet ? DataDict.Coupon_Channel_Tiktok : DataDict.Coupon_Channel_Shopping;
                    var putInParam = new PutInCouponEntity
                    {
                        ID = 0,
                        CardVoucherRuleID = specCoupon.CVRID,
                        Type = (Mc.CouponCenter.Enum.CardVoucherType)specCoupon.Type,
                        PutInChannelID = specCoupon.PutInChannelID,
                        StoreCount = specCoupon.StoreCount,

                        IsEPMaxGetInfinite = true,//是否开启每人无限领取
                        IsEDMaxGetInfinite = true,//是否开启每日无限领取
                        IsEPEDMaxGetInfinite = true,//否开启每人每日无限领取
                        ThirdPartyID = specCoupon.ProductID,//商品ID，作为一级ID
                        ThirdPartyName = specCoupon.ProductID.ToString(),//商品ID
                        ThirdPartyItemID = specCoupon.SpecID + "_" + specCoupon.CVRID,//规格ID+CVRID，作为二级ID
                    };

                    putInParamsToAdd.Add(putInParam);
                    #endregion
                }
            }

            try
            {

                if (putInParamsToDelete.Count > 0 || putInParamsToUpdate.Count > 0 || putInParamsToAdd.Count > 0)
                {

                    var request = new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                    {
                        DeletePutInCoupon = putInParamsToDelete,
                        UpdatePutInCoupon = putInParamsToUpdate,
                        AddPutInCoupon = putInParamsToAdd,

                        MallID = mallID,
                        ShopID = productCouponType == ProductCouponType.ShopCoupon ? shopID : 0,
                        UserID = userId,
                        UserName = userName,
                    };

                    //var requestJson = Newtonsoft.Json.JsonConvert.SerializeObject(request);

                    var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(request);
                    if (response.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        foreach (var specCoupon in specCouponList)
                        {
                            ///ThirdPartyID+ThirdPartyItemID作为key值
                            var key = specCoupon.ProductID + "" + specCoupon.SpecID + "_" + specCoupon.CVRID;

                            if (response.Data.ItemResult.ContainsKey(key))
                            {
                                var itemResult = response.Data.ItemResult[key];
                                specCoupon.PutInID = itemResult.PutInID;
                            }
                        }
                    }
                    else
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = response.Message;
                    }
                }

            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }


            return result;
        }

        /// <summary>
        /// 根据CVRID集合获取券模板信息
        /// </summary>
        /// <param name="cvrIds"></param>
        /// <returns></returns>
        public Result<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListModel> GetCVRByIds(List<long> cvrIds)
        {
            var result = new Result<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListModel>();

            var getCouponRuleInList = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>();

            foreach (var item in cvrIds)
            {
                getCouponRuleInList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In
                {
                    CVRID = item
                });
            }
            
            var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam { GetCouponRuleInList = getCouponRuleInList });
            if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Data = couponResponse.Data;
            }
            else
            {
                result.Code = CodeEnum.Error;
                result.Message = couponResponse.Message;

            }
            return result;
        }

        #endregion

        #region 券订单相关操作
        /// <summary>
        /// 根据订单明细来解冻券
        /// 同一个时间内，一笔订单明细不可能存在多个未完成的退款单，所以当前冻结状态下的CouponOrderDetail一定属于同一笔退款下的
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="orderDetailID"></param>
        public void ThawCouponByOrderDetailId(long mallID, long uid, string uName, int dateSource, long orderDetailID)
        {
            var allFreezedCouponOrderDetails = CODetailRepo.GetList(x => x.OrderDetailID == orderDetailID && x.CODetailStatus == Enum.CODetailStatus.Freezed);

            if (allFreezedCouponOrderDetails.Count <= 0)
            {
                return;//不存在冻结状态下的券订单明细，无需解冻
            }

            var allBusIds = allFreezedCouponOrderDetails.Select(x => x.BusinessID).Distinct().ToList();

            foreach (var busId in allBusIds)
            {
                var request = new Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = false,//不要求全部成功
                    MallID = mallID,
                    UserID = uid,
                    BussinessID = busId,
                    IsFreeze = false,//解冻
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商解冻" : uName,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {
                    //解冻成功后，需要同步解冻CouponOrderDetail的状态
                    CODetailRepo.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Sent));

                }
                else
                {
                    //TODO: 本期不处理解冻失败的情况
                }
            }
        }
        #endregion

        #region 电子券商品数据完整性检查

        /// <summary>
        /// 电子券商品数据完整性检查
        /// 电子券商品下规格必须至少投放一个券
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public Result<bool> CheckCouponProduct(Product product, UnitOfWork work)
        {
            Result<bool> result = new Result<bool>();
            long pid = product.ID;
            //抖音码不需要券
            if (product.ProductPlatform == ProductPlatformEnum.TiktokCode) {
                return result;
            }
            var allSpecCoupons = SpecCouponRep.GetList(x => x.ProductID == pid && x.Status == Status.Normal && x.PutInID > 0);
            
            var productSpecList = work.ProductSpec.GetListByProductID(pid);

            foreach (var productSpec in productSpecList)
            {
                var exsitSpecCoupon = allSpecCoupons.Any(x => x.SpecID == productSpec.ID);
                if (exsitSpecCoupon == false)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = productSpec.PropertyValueNames + "规格未绑定任何券，禁止上架";
                    return result;
                }
            }

            return result;

        }

        #endregion

        #region 删除某商品下所有投放，用于商品删除时

        /// <summary>
        /// 删除某商品下所有投放，用于商品删除时
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public void RollBackAllPutInByPID(long pid,long mallID,long userId,string userName)
        {
            var specCouponList = SpecCouponRep.GetList(x => x.ProductID == pid && x.Status == Status.Normal && x.PutInID > 0);
            if (specCouponList.Count <= 0)
            {
                return;
            }
            var putInParamsToDelete = new List<PutInCouponEntity>();
            foreach (var specCoupon in specCouponList)
            {
                var putInParam = new PutInCouponEntity
                {
                    ID = specCoupon.PutInID,
                    CardVoucherRuleID = specCoupon.CVRID,
                    ThirdPartyID = specCoupon.ProductID,//商品ID，作为一级ID
                    ThirdPartyName = specCoupon.ProductID.ToString(),//商品ID
                    ThirdPartyItemID = specCoupon.SpecID + "_" + specCoupon.CVRID,//规格ID+CVRID，作为二级ID
                };

                putInParamsToDelete.Add(putInParam);
            }

            var request = new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
            {
                DeletePutInCoupon = putInParamsToDelete,

                MallID = mallID,
                UserID = userId,
                UserName = userName,

            };

            var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(request);
            if (response.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                //删除投放成功或失败的结果不管，默认删除一定会成功
            }

            foreach (var specCoupon in specCouponList)
            {
                specCoupon.Status = Status.Deleted;
            }
            var specCouponIdS = specCouponList.Select(x => x.ID).Distinct().ToList();
            SpecCouponRep.UpdateMany(x => specCouponIdS.Contains(x.ID), u => u.Set(x => x.Status, Status.Deleted));

        }

        #endregion
    }
}
