using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Tiktok.Model;
using ShoppingMall.CMS.BusinessModel.Tiktok.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Tiktok;
using ShoppingMall.Entity;
using ShoppingMall.General.GeneralService;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Service;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;

namespace ShoppingMall.CMS.Business.Tiktok
{
    /// <summary>
    /// 抖音订单相关
    /// </summary>
    public class TiktokOrderBusiness
    {
        #region GetInstance

        private static Lazy<TiktokOrderBusiness> _instance = new Lazy<TiktokOrderBusiness>(() => new TiktokOrderBusiness());
        public static TiktokOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }


        #endregion

        #region 仓储

        private TiktokAppletOrderRepository tiktokAppletOrderRep => RepositoryContainer.Resolve<TiktokAppletOrderRepository>();

        private CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();


        #endregion

        /// <summary>
        /// 根据二维码查询券信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result<TiktokQueryOrderCouponModel>> QueryVerifyInfo(TiktokQueryOrderCouponRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result<TiktokQueryOrderCouponModel>();
            if ((currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.GroupShopUser)
               && request.ShopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，shopid不能为空";
                return result;
            }
            TiktokAppletConfig config = TiktokAppletGeneralService.GetInstance.GetClientToken(request.MallID);
            if (config == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请检查抖音相关配置";
                return result;
            }
            var req = new CheckCodeRequest();
            req.EncryptedData = request.EncryptedData;
            var res = await CheckCodeService.GetInstance.Execute(req, request.MallID, config.ClientToken, request.OutOrderNo);
            if (!res.Data.IsSuccess())
            {
                result.Code = CodeEnum.Error;
                result.Message = $"验券准备失败：{res.Data.Description}{(string.IsNullOrWhiteSpace(res.Extra?.SubDescription) ? "" : ("_" + res.Extra.SubDescription))}";
                return result;
            }
            if (res.Data.Certificates.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "无可核销数量";
                return result;
            }
            string tiktokOrderId = res.Data.OrderId;
            var tiktokOrder = await tiktokAppletOrderRep.GetAsync(x => x.MallID == request.MallID && x.TiktokOrderID == tiktokOrderId);
            if (tiktokOrder == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到指定的订单信息";
                return result;
            }
            Order order;
            OrderDetail orderDetail;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = await work.OrderRep.GetAsync(x => x.ID == tiktokOrder.OrderID);
                orderDetail = await work.OrderDetailRep.GetAsync(x => x.ID == tiktokOrder.OrderDetailID);
            }
            if (request.ShopID > 0 && !tiktokOrder.TiktokShopIdList.Contains(request.ShopID))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "该商户无法核销";
                return result;
            }
            var couponOrderDetailList = await couponOrderDetailRep.GetListAsync(x => x.OrderID == tiktokOrder.OrderID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            foreach (var item in res.Data.Certificates)
            {
                var couponOrderDetail = couponOrderDetailList.FirstOrDefault(x => x.ThirdItemOrderID == item.ItemOrderId);
                if (couponOrderDetail!.CertificateID == item.CertificateId)
                {
                    continue;
                }
                await couponOrderDetailRep.UpdateOneAsync(x => x.ID == couponOrderDetail.ID, x => x.Set(t => t.CertificateID, item.CertificateId));
            }
            var photoUrl = await GetProductPhoto(orderDetail.ProductID);
            var couponDetail = couponOrderDetailList.FirstOrDefault();
            string availablePeriod = $"{couponDetail!.UseStartTime.ToString("yyyy-MM-dd HH:mm:ss")}-{couponDetail!.UseEndTime.ToString("yyyy-MM-dd HH:mm:ss")}";
            string shopName = "";
            if (request.ShopID > 0)
            {
                var shop = await shopShowConfigRep.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID);
                shopName = shop.ShopName;
            }
            else
            {
                var shop = await shopShowConfigRep.GetAsync(x => x.MallID == request.MallID && x.ShopID != BusinessConfig.VirtulShopID, sortType: MallCoo.Framework.MongoDB.SortType.Descending);
                shopName = shop.MallName;
            }
            result.Data = new TiktokQueryOrderCouponModel
            {
                Quantity = res.Data.Certificates.Count,
                OrderPrice = order.TotalPrice,
                ProductName = orderDetail.ProductName,
                SkuName = orderDetail.PropertyValueNames,
                ProductPhoto = photoUrl,
                AvailablePeriod = availablePeriod,
                VerifyShop = shopName
            };
            return result;
        }

        private async Task<string> GetProductPhoto(long productId)
        {
            var photo = await photoRep.GetAsync(x => x.Status == Mc.Mall.Enum.Status.Normal && x.IsDefault && x.RID == productId && x.Type == Enum.PhotoType.ProductPhoto);
            return photo?.Url ?? "";
        }

        /// <summary>
        /// 抖音码核销
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result<TiktokOrderVerifyModel>> Verify(TiktokOrderVerifyRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result<TiktokOrderVerifyModel>();
            if ((currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.GroupShopUser)
                && request.ShopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，shopid不能为空";
                return result;
            }
            if (request.Quantity <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "核销数量不能为0";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.EncryptedData))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，请传入二维码参数";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.OutOrderNo))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，请传入二维码参数";
                return result;
            }
            TiktokAppletConfig config = TiktokAppletGeneralService.GetInstance.GetClientToken(request.MallID);
            if (config == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请检查抖音相关配置";
                return result;
            }
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.OrderTradeNo == request.OutOrderNo);
            }
            if (order == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查到订单信息";
                return result;
            }
            var tiktokOrder = await tiktokAppletOrderRep.GetAsync(x => x.MallID == request.MallID && x.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (tiktokOrder == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到订单信息";
                return result;
            }
            var now = DateTime.Now;
            if (tiktokOrder.TiktokCodeTimeType == 1 && tiktokOrder.TiktokCodeSTime > now)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前未到核销时间";
                return result;
            }
            var req = new CheckCodeRequest();
            req.EncryptedData = request.EncryptedData;
            var res = await CheckCodeService.GetInstance.Execute(req, request.MallID, config.ClientToken, request.OutOrderNo);
            if (!res.Data.IsSuccess())
            {
                result.Code = CodeEnum.Error;
                result.Message = $"验券失败：{res.Data.Description}{(string.IsNullOrWhiteSpace(res.Extra?.SubDescription) ? "" : ("_" + res.Extra.SubDescription))}";
                return result;
            }
            if (res.Data.Certificates == null || res.Data.Certificates.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "无可核销数量";
                return result;
            }
            if (res.Data.Certificates.Count < request.Quantity)
            {
                result.Code = CodeEnum.Error;
                result.Message = "核销数量不足，请重新扫码核销";
                return result;
            }
            string tiktokOrderId = res.Data.OrderId;

            if (request.ShopID > 0 && !tiktokOrder.TiktokShopIdList.Contains(request.ShopID))
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前券无法在该商户核销";
                return result;
            }

            if (request.ShopID > 0 && !tiktokOrder.TiktokShopIdList.Contains(request.ShopID))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "该商户无法核销";
                return result;
            }

            return await TiktokVerify(request, res.Data, order, tiktokOrder, config, currentCMSUser);
        }

        /// <summary>
        /// 抖音码核销
        /// </summary>
        /// <param name="request"></param>
        /// <param name="data"></param>
        /// <param name="order"></param>
        /// <param name="tiktokOrder"></param>
        /// <param name="config"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        private async Task<Result<TiktokOrderVerifyModel>> TiktokVerify(TiktokOrderVerifyRequest request, CheckCodeModel data, Order order, Entity.Tiktok.TiktokAppletOrder tiktokOrder, TiktokAppletConfig config, CMSUserSModel currentCMSUser)
        {
            var result = new Result<TiktokOrderVerifyModel>();
            var req = new VerifyCodeRequest();
            req.OrderId = tiktokOrder.TiktokOrderID;
            req.VerifyToken = data.VerifyToken;
            req.Certificates = new List<certificateM>();
            foreach (var item in data.Certificates)
            {
                if (req.Certificates.Count == request.Quantity)
                {
                    break;
                }
                req.Certificates.Add(new certificateM
                {
                    CertificateId = item.CertificateId,
                    EncryptedCode = item.EncryptedCode
                });
            }


            Result<PoiInfoM> poiInfoRes = await GetPoiInfo(request, config);
            if (poiInfoRes.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = poiInfoRes.Message;
                return result;
            }
            req.PoiInfo = JsonConvert.SerializeObject(poiInfoRes.Data);
            var res = await VerifyCodeService.GetInstance.Execute(req, request.MallID, config.ClientToken, order.OrderNo);
            if (!res.Data.IsSuccess())
            {
                result.Code = CodeEnum.Error;
                result.Message = $"验券失败：{res.Data.Description}{(string.IsNullOrWhiteSpace(res.Extra?.SubDescription) ? "" : ("_" + res.Extra.SubDescription))}";
                return result;
            }
            var couponOrderDetailList = await couponOrderDetailRep.GetListAsync(x => x.OrderID == tiktokOrder.OrderID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            int verifyFailCount = 0;
            int verifySuccessCount = 0;
            string verifyFailMsg = "";
            int verification = 1;
            long verifyShopId = 0;
            string verifyShopName = "";
            if (request.ShopID > 0)
            {
                var shopDto= MallShopBusiness.GetInstance.GetShopById(request.MallID, request.ShopID);
                verification = 2;
                verifyShopId = request.ShopID;
                verifyShopName = shopDto.Name;
            }
            foreach (var item in res.Data.VerifyResults)
            {
                //验券失败
                if (item.ResultCode != 0)
                {
                    verifyFailCount++;
                    verifyFailMsg += item.ResultMsg + ";";
                    continue;
                }
              
                var couponOrderDetail = couponOrderDetailList.FirstOrDefault(x => x.ThirdItemOrderID == item.ItemOrderId);
                await couponOrderDetailRep.UpdateOneAsync(x => x.ID == couponOrderDetail!.ID, x => x.Set(t => t.ThirdVerifyID, item.VerifyId).Set(t => t.Verification, verification)
                .Set(t => t.CODetailStatus, Enum.CODetailStatus.Used).Set(t => t.VCode, item.CertificateCode).Set(t => t.VerifyTime, DateTime.Now)
                .Set(t => t.VerifyShopID, verifyShopId)
                .Set(t => t.VerifyShopName, verifyShopName)
                .Set(t => t.CancelSyncStatus, 0)
                .Set(t => t.VerifyUser, currentCMSUser.Name)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.Name).Set(t => t.UpdatorID, currentCMSUser.ID));
                verifySuccessCount++;
            }

            OrderDetail orderDetail;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetail = await work.OrderDetailRep.GetAsync(x => x.ID == tiktokOrder.OrderDetailID);
            }
            var photoUrl = await GetProductPhoto(orderDetail.ProductID);
            var couponDetail = couponOrderDetailList.FirstOrDefault();
            string availablePeriod = $"{couponDetail!.UseStartTime.ToString("yyyy-MM-dd HH:mm:ss")}-{couponDetail!.UseEndTime.ToString("yyyy-MM-dd HH:mm:ss")}";
            var model = new TiktokOrderVerifyModel();
            model.SuccessCount = verifySuccessCount;
            model.FailCount = verifyFailCount;
            model.OrderPrice = order.TotalPrice;
            model.ProductName = orderDetail.ProductName;
            model.SkuName = orderDetail.PropertyValueNames;
            model.ProductPhoto = photoUrl;
            model.AvailablePeriod = availablePeriod;
            model.VerifyShop = poiInfoRes.Data.ShopName;
            result.Data = model;
            result.Message = $"成功核销{verifySuccessCount}张{(verifyFailCount == 0 ? "" : ($"，失败{verifyFailCount}张"))}";
            return result;
        }

        /// <summary>
        /// 获取poi信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task<Result<PoiInfoM>> GetPoiInfo(TiktokOrderVerifyRequest request, TiktokAppletConfig config)
        {
            var result = new Result<PoiInfoM>();
            string poiId = config.ThirdShopID;
            string shopName = "";
            string ext_shopId = request.MallID.ToString();
            //判断是否开启分账
            if (request.ShopID > 0 && config.OpenSubAccount)
            {
                var thirdRes = await GetThirdCodeByShopIDService.GetInstance.Execute(new ThirdParty.Service.Impl.McOpenService.Request.GetThirdCodeByShopIDRequest(request.MallID, request.ShopID, "tiktokads", 2), request.MallID);
                // 商户核销 需要接口获取
                if (thirdRes.Code != 1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"获取商户门店ID失败：{thirdRes.Message}";
                    return result;
                }
                poiId = thirdRes.Data?.FirstOrDefault(x => x.ShopID == request.ShopID)?.ShopCode ?? "";
                if (string.IsNullOrWhiteSpace(poiId))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"请配置商户的对应抖音的POiID";
                    return result;
                }
                var shop = await shopShowConfigRep.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID);
                shopName = shop.ShopName;
                ext_shopId = request.ShopID.ToString();
            }
            else
            {
                var shop = await shopShowConfigRep.GetAsync(x => x.MallID == request.MallID && x.ShopID != BusinessConfig.VirtulShopID, sortType: MallCoo.Framework.MongoDB.SortType.Descending);
                shopName = shop.MallName;
            }
            var poiInfo = new PoiInfoM();
            poiInfo.ValidPoiIdStr = poiId;
            poiInfo.ExtValidShopId = ext_shopId;
            poiInfo.ShopName = shopName;
            result.Data = poiInfo;
            return result;
        }

        /// <summary>
        /// 撤销核销查询
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result<TiktokOrderVerifyInfoModel>> QueryCancelVerifyInfo(TiktokOrderCancelVerifyRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result<TiktokOrderVerifyInfoModel>();
            if (string.IsNullOrWhiteSpace(request.VCode))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，券码必传";
                return result;
            }
            if ((currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.GroupShopUser)
                && request.ShopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，shopid不能为空";
                return result;
            }
            var couponOrderDetail = await couponOrderDetailRep.GetAsync(x => x.MallID == request.MallID && x.VCode == request.VCode);
            if (couponOrderDetail == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到券信息";
                return result;
            }
            if (request.ShopID > 0 && request.ShopID != couponOrderDetail.VerifyShopID)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "不是核销商户，无法撤销核销";
                return result;
            }
            if (request.ShopID > 0 && couponOrderDetail.Verification == 1)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "当前无法撤销核销";
                return result;
            }
            var tiktokOrder = await tiktokAppletOrderRep.GetAsync(x => x.MallID == request.MallID && x.OrderID == couponOrderDetail.OrderID);
            if (tiktokOrder == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到订单信息";
                return result;
            }
            if (request.ShopID > 0 && couponOrderDetail.VerifyShopID != request.ShopID)
            {
                result.Code = CodeEnum.Error;
                result.Message = "无权限撤销核销";
                return result;
            }
            Order order;
            OrderDetail orderDetail;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = await work.OrderRep.GetAsync(x => x.ID == couponOrderDetail.OrderID);
                orderDetail = await work.OrderDetailRep.GetAsync(x => x.ID == couponOrderDetail.OrderDetailID);
            }
            var photoUrl = await GetProductPhoto(orderDetail.ProductID);
            string availablePeriod = $"{couponOrderDetail!.UseStartTime.ToString("yyyy-MM-dd HH:mm:ss")}-{couponOrderDetail!.UseEndTime.ToString("yyyy-MM-dd HH:mm:ss")}";
            string shopName = "";
            if (couponOrderDetail.Verification == 2)
            {
                var shop = await shopShowConfigRep.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID);
                shopName = shop.ShopName;
            }
            else
            {
                var shop = await shopShowConfigRep.GetAsync(x => x.MallID == request.MallID && x.ShopID != BusinessConfig.VirtulShopID, sortType: MallCoo.Framework.MongoDB.SortType.Descending);
                shopName = shop.MallName;
            }
            var model = new TiktokOrderVerifyInfoModel();
            model.OrderPrice = order.TotalPrice;
            model.ProductName = orderDetail.ProductName;
            model.SkuName = orderDetail.PropertyValueNames;
            model.ProductPhoto = photoUrl;
            model.AvailablePeriod = availablePeriod;
            model.VerifyShop = shopName;
            model.VerifyTime = couponOrderDetail.VerifyTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
            model.VerifyUser = couponOrderDetail.VerifyUser;
            model.VCode = couponOrderDetail.VCode;
            result.Data = model;
            return result;
        }


        /// <summary>
        /// 撤销核销
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result<string>> CancelVerify(TiktokOrderCancelVerifyRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result<string>();
            if ((currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || currentCMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.GroupShopUser)
                && request.ShopID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，shopid不能为空";
                return result;
            }
            var couponOrderDetail = await couponOrderDetailRep.GetAsync(x => x.MallID == request.MallID && x.VCode == request.VCode);
            if (couponOrderDetail == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到券信息";
                return result;
            }
            if (request.ShopID > 0 && request.ShopID != couponOrderDetail.VerifyShopID)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "不是核销商户，无法撤销核销";
                return result;
            }
            if (request.ShopID > 0 && couponOrderDetail.Verification == 1)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "当前无权限撤销核销";
                return result;
            }
            if (string.IsNullOrWhiteSpace(couponOrderDetail.ThirdVerifyID))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "当前无法撤销核销";
                return result;
            }
            TiktokAppletConfig config = TiktokAppletGeneralService.GetInstance.GetClientToken(request.MallID);
            if (config == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请检查抖音相关配置";
                return result;
            }
            var tiktokOrder = await tiktokAppletOrderRep.GetAsync(x => x.MallID == request.MallID && x.OrderID == couponOrderDetail.OrderID);
            if (tiktokOrder == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到订单信息";
                return result;
            }
            if (request.ShopID > 0 && couponOrderDetail.VerifyShopID != request.ShopID)
            {
                result.Code = CodeEnum.Error;
                result.Message = "无权限撤销核销";
                return result;
            }
            var req = new VerifyCancelRequest();
            req.CertificateId = couponOrderDetail.CertificateID;
            req.OrderId = tiktokOrder.TiktokOrderID;
            req.VerifyId = couponOrderDetail.ThirdVerifyID;
            var cancelRes = await VerifyCancelService.GetInstance.Execute(req, request.MallID, config.ClientToken, request.VCode);
            if (cancelRes.Data == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = $"接口异常，请重试";
                return result;
            }
            if (!cancelRes.Data.IsSuccess())
            {
                result.Code = CodeEnum.Error;
                result.Message = $"撤销失败：{cancelRes.Data.Description}{(string.IsNullOrWhiteSpace(cancelRes.Extra?.SubDescription) ? "" : ("_" + cancelRes.Extra.SubDescription))}";
                couponOrderDetailRep.UpdateOne(x => x.ID == couponOrderDetail.ID, x => x.Set(t => t.CancelSyncStatus, 1));
                return result;
            }
            couponOrderDetailRep.UpdateOne(x => x.ID == couponOrderDetail.ID, x => x.Set(t => t.CancelTime, DateTime.Now).Set(t => t.CODetailStatus, Enum.CODetailStatus.Sent)
            .Set(t => t.ThirdVerifyID, "")
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.Name).Set(t => t.UpdatorID, currentCMSUser.ID));
            result.Data = couponOrderDetail.VCode;
            return result;
        }

    }
}
