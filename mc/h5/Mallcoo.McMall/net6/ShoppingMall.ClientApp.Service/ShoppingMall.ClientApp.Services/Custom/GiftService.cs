using Mall.Entity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Gift;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 酒鬼酒- 转赠 Service
    /// </summary>
    public class GiftService
    {
        #region GetInstance

        private static Lazy<GiftService> _instance = new Lazy<GiftService>(() => new GiftService());
        public static GiftService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 转赠
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GiftSendResponse> SendAsGift(GiftSendRequest request, long uid)
        {

            #region. 基础数据校验
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "用户信息未获取");
            }
            var userName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);
            var avatar = user.Avatar;

            //1.1 用户转赠锁
            bool lockedForce = GiftBusiness.GetInstance.Lock(uid);
            if (!lockedForce)
            {
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.RepeatSubmit, "当前正在进行转赠操作，请勿重复提交");
            }
            //1.2 酒窖是否支持转赠、剩余数量和转赠数量
            var wineCellar = WineCellarBusiness.GetInstance.getByID(request.WineCellarID, request.MallID, uid);
            if (wineCellar == null || wineCellar.CellarStatus == CellarStatus.Invalid)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "未找到酒窖信息，请刷新重试");
            }


            if (wineCellar.Quantity < request.Quantity)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "最大可转赠数量" + wineCellar.Quantity);
            }
            if (wineCellar.CellarStatus == CellarStatus.UnCustom)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "当前酒窖状态不可转赠");
            }
            if (wineCellar.ExpireTime <= DateTime.Now)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "当前酒窖单已过期，无法转赠");
            }
            if (wineCellar.RecycleTime <= DateTime.Now)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "当前已经过了回收时间无法转赠");
            }
            var cOrder = CustomOrderBusiness.GetInstance.GetCustomOrder(wineCellar.COrderID);
            if (cOrder == null)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "数据有误，未查询到指定的订单信息");
            }
            if (cOrder.OrderDepositStatus == OrderDepositStatusEnum.MakingTag || cOrder.COrderStatus == COrderStatus.UnCustom)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "当前状态，不可转赠");
            }
            #endregion

            //2. 更新酒窖的Quantity -gift数量
            var operateRes = WineCellarBusiness.GetInstance.OperatingQuantity(wineCellar.ID, 0 - request.Quantity, null);
            if (operateRes == null || operateRes.Quantity < 0)
            {
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "酒窖剩余数量不足以转赠");
            }
            var orderSkuList = WineCellarBusiness.GetInstance.GetUsableOrderSkus(wineCellar.MallID, wineCellar.ID, wineCellar.COrderID, wineCellar.COrderDetailID, request.Quantity);
            CellarStatus? cellarStatus = null;
            if (wineCellar.CellarStatus == CellarStatus.Gifted || wineCellar.CellarStatus == CellarStatus.Gifting
                || wineCellar.CellarStatus == CellarStatus.Send || wineCellar.CellarStatus == CellarStatus.Transfered
                || wineCellar.CellarStatus == CellarStatus.UnSend)
            {
                cellarStatus = CellarStatus.Customing;
            }
            if (orderSkuList.Count != request.Quantity)
            {

                //归还数量到酒窖
                WineCellarBusiness.GetInstance.OperatingQuantity(wineCellar.ID, request.Quantity, null, cellarStatus);
                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(CodeEnum.Error, "可转赠数量不足");
            }
            //3. 生成转赠记录
            var insertRes = GiftBusiness.GetInstance.InsertGiftRecord(wineCellar, uid, userName, avatar, request.Title, request.SubTitle,
                request.Quantity);
            if (insertRes.Code != Code.CodeEnum.Success)
            {
                //归还数量到酒窖
                WineCellarBusiness.GetInstance.OperatingQuantity(wineCellar.ID, request.Quantity, null, cellarStatus);

                //释放转赠锁
                GiftBusiness.GetInstance.ReleaseLock(uid);
                return ResponseModel<GiftSendResponse>.Error(insertRes.Code, insertRes.Message);
            }
            SaveGiftCustomize(insertRes.Data.ID, wineCellar, user);
            //WineCellarBusiness.GetInstance.UpdateOrderSkuStatus(orderSkuList.Select(x => x.ID).ToList(), CustomOrderSkuStatus.Grant, uid, userName);
            //GiftBusiness.GetInstance.InsertTask(orderSkuList, insertRes.Data.MallID, insertRes.Data.ShopID, (int)CustomOrderSkuStatus.Completed, (int)CustomOrderSkuStatus.Grant, "发起转赠", uid, userName);
            GiftSendResponse response = new GiftSendResponse()
            {
                ID = insertRes.Data.ID,
                GiftCode = insertRes.Data.GiftCode
            };
            //4. 释放转赠锁
            GiftBusiness.GetInstance.ReleaseLock(uid);

            return new ResponseModel<GiftSendResponse>(response); ;
        }


        /// <summary>
        /// 保存定制配置
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="wineCellar"></param>
        private void SaveGiftCustomize(long giftId, WineCellar wineCellar, User user)
        {
            List<CellarCustomizeDetail> cellarCustomizeDetailList = WineCellarBusiness.GetInstance.GetCellarCustomizeDetail(wineCellar.MallID, wineCellar.ID);
            if (cellarCustomizeDetailList.Count > 0)
            {
                SaveGiftCustomizeByCellar(giftId, cellarCustomizeDetailList, wineCellar, user);
            }
            else
            {
                List<OrderCustomizeDetail> customizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(wineCellar.COrderID, wineCellar.COrderDetailID);
                SaveGiftCustomizeByOrder(giftId, customizeList, wineCellar, user);
            }
        }

        /// <summary>
        /// 通过订单定制信息保存
        /// </summary>
        /// <param name="giftId"></param>
        /// <param name="customizeList"></param>
        private void SaveGiftCustomizeByOrder(long giftId, List<OrderCustomizeDetail> customizeList, WineCellar wineCellar, User user)
        {
            var cellarCustomizeList = new List<CellarCustomizeDetail>();
            foreach (var item in customizeList)
            {
                var cellarCustomize = ModelConverter.ConvertObject<OrderCustomizeDetail, CellarCustomizeDetail>(item);
                cellarCustomize.ID = 0;
                cellarCustomize.DetailType = CustomizeDetailTypeEnum.Gift;
                cellarCustomize.RID = giftId;
                cellarCustomize.CreateTime = DateTime.Now;
                cellarCustomize.UpdateTime = DateTime.Now;
                cellarCustomize.Creator = user.NickName;
                cellarCustomize.Updator = user.NickName;
                cellarCustomize.CreatorID = user.ID;
                cellarCustomize.UpdatorID = user.ID;
                cellarCustomizeList.Add(cellarCustomize);

            }
            var photos = CustomPhotoBusiness.GetInstance.GetPhotos(wineCellar.MallID, wineCellar.COrderDetailID, new List<CustomPhotoType> { CustomPhotoType.Order_WishTitle, CustomPhotoType.Order_WishContent });
            var customPhotos = new List<CustomPhoto>();
            foreach (var item in photos)
            {
                item.ID = 0;
                item.Type = item.Type == CustomPhotoType.Order_WishTitle ? CustomPhotoType.Gift_WishTitle : CustomPhotoType.Gift_WishContent;
                item.RID = giftId;
                item.CreateTime = DateTime.Now;
                customPhotos.Add(item);
            }
            CustomPhotoBusiness.GetInstance.InsertBatch(customPhotos);
        }

        /// <summary>
        /// 通过酒窖单定制信息保存
        /// </summary>
        /// <param name="giftId"></param>
        /// <param name="cellarCustomizeDetailList"></param>
        private void SaveGiftCustomizeByCellar(long giftId, List<CellarCustomizeDetail> cellarCustomizeDetailList, WineCellar wineCellar, User user)
        {
            foreach (var item in cellarCustomizeDetailList)
            {
                item.ID = 0;
                item.RID = giftId;
                item.DetailType = CustomizeDetailTypeEnum.Gift;
                item.CreateTime = DateTime.Now;
                item.UpdateTime = DateTime.Now;
                item.Creator = user.NickName;
                item.Updator = user.NickName;
                item.CreatorID = user.ID;
                item.UpdatorID = user.ID;
            }
            WineCellarBusiness.GetInstance.SaveCellarCustomizeDetail(cellarCustomizeDetailList);
            var photos = CustomPhotoBusiness.GetInstance.GetPhotos(wineCellar.MallID, wineCellar.ID, new List<CustomPhotoType> { CustomPhotoType.Cellar_WishTitle, CustomPhotoType.Cellar_WishContent });
            var customPhotos = new List<CustomPhoto>();
            foreach (var item in photos)
            {
                item.ID = 0;
                item.Type = item.Type == CustomPhotoType.Cellar_WishTitle ? CustomPhotoType.Gift_WishTitle : CustomPhotoType.Gift_WishContent;
                item.RID = giftId;
                item.CreateTime = DateTime.Now;
                customPhotos.Add(item);
            }
            CustomPhotoBusiness.GetInstance.InsertBatch(customPhotos);
        }

        /// <summary>
        /// 获取转赠明细
        /// </summary>
        /// <returns></returns>
        public ResponseModel<GiftDetailResponse> GetDetail(GiftGetDetailRequest request, long uid)
        {
            var result = new ResponseModel<GiftDetailResponse>() { Data = new GiftDetailResponse() };
            GiftRecord giftRecord = null;
            if (string.IsNullOrWhiteSpace(request.GiftCode))
            {
                if (uid == 0)
                {
                    result.Code = CodeEnum.UserTokenError;
                    result.Message = "当前登录信息有误，清重新登录";
                    return result;
                }
                if (request.BtnType == 1 || request.BtnType == 2)
                {
                    //若酒窖还有数量则还可以继续寄存或转库
                    var cellar = WineCellarBusiness.GetInstance.getByID(request.CellarID.Value, request.MallID, uid);
                    if (cellar.Quantity > 0) { return result; }
                }
                giftRecord = GiftBusiness.GetInstance.GetByCellarID(request.MallID, request.CellarID.Value, uid).FirstOrDefault();

                if (giftRecord == null) { return result; }
            }
            else
            {
                giftRecord = GiftBusiness.GetInstance.GetByCode(request.MallID, request.GiftCode);
            }

            if (giftRecord == null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未找到对应转赠信息";
                return result;
            }
            var wineCellar = WineCellarBusiness.GetInstance.getByID(giftRecord.CellarID, request.MallID, giftRecord.UID);
            if (wineCellar == null || wineCellar.CellarStatus == CellarStatus.Invalid)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "未找到酒窖信息，请刷新重试";
                return result;
            }
            CustomOrder cOrder = CustomOrderBusiness.GetInstance.GetCustomOrder(wineCellar.COrderID);
            CustomOrderDetail cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(wineCellar.COrderDetailID);

            ShoppingMall.Entity.Photo photo = PhotoBusiness.GetInstance.GetPhotos(cOrderDetail.ProductID, PhotoType.ProductPhoto).FirstOrDefault();

            GiftDetailResponse item = new GiftDetailResponse();

            item.ID = giftRecord.ID;
            item.CellarNo = wineCellar.CellarNo;
            item.Quantity = giftRecord.Quantity;
            item.ButTime = cOrder.CreateTime;
            item.DeliverType = cOrder.DeliverType;
            var valueNames = cOrderDetail.PropertyValueNames.Split(',');
            item.ProductName = cOrderDetail.ProductName;
            item.PropertyValueName1 = valueNames.Length >= 1 ? valueNames[0] : "";
            item.PropertyValueName2 = valueNames.Length >= 2 ? valueNames[1] : "";


            item.Title = giftRecord.Title;
            item.SubTitle = giftRecord.SubTitle;
            item.GiftStatus = giftRecord.GiftStatus;
            item.SenderAvatar = giftRecord.SenderAvatar;

            //商品默认图片
            item.Photo = photo.Url;
            item.SalePrice = cOrderDetail.OrlSalePrice;
            item.SalePoints = cOrderDetail.OrlSalePoint;
            item.SubTotalPrice = Convert.ToDouble(Convert.ToDecimal(cOrderDetail.OrlSalePrice) * item.Quantity);
            item.SubTotalPoints = Convert.ToDouble(Convert.ToDecimal(cOrderDetail.OrlSalePoint) * item.Quantity);
            item.DepositItemName = wineCellar.DepositName;
            item.GiftCode = giftRecord.GiftCode;
            List<CellarCustomizeDetail> cellarCustomizeDetailList = WineCellarBusiness.GetInstance.GetCellarCustomizeDetail(wineCellar.MallID, giftRecord.ID, CustomizeDetailTypeEnum.Gift);
            if (cellarCustomizeDetailList.Count > 0)
            {
                GetCustomizeByCellar(item, cellarCustomizeDetailList, wineCellar, cOrder);
            }
            else
            {
                GetCustomizeByOrder(item, wineCellar, cOrder, cOrderDetail);
            }

            result.Data = item;
            return result;
        }

        private void GetCustomizeByCellar(GiftDetailResponse item, List<CellarCustomizeDetail> customizeList, WineCellar wineCellar, CustomOrder cOrder)
        {
            List<long> wineLabelIds = customizeList.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).Distinct().ToList();
            List<long> wineLabelBackIds = customizeList.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).Distinct().ToList();
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(cOrder.MallID, wineLabelIds, wineLabelBackIds);
            var wineLable = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            item.WineLabelName = wineLable != null ? wineLable.Property2 : "";
            item.WineLabelPhoto = wineLable != null ? wineLable.Photo1 : "";

            var wineLableBack = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            item.WineLabelName = wineLableBack?.Property2 ?? "";
            item.WineLabelBackPhoto = wineLableBack != null ? wineLableBack.Photo1 : "";
            //获取3D图片相关合成图
            if (cOrder.ActType == ActTypeEnum.Creation)
            {
                var wishes = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                item.WishTitleImg = wishes?.Photo1 ?? "";
                item.WishContentImg = wishes?.Photo2 ?? "";
            }
            else
            {
                var photos_3d = CustomPhotoBusiness.GetInstance.GetPhotos(cOrder.MallID, wineCellar.ID, new List<CustomPhotoType> { CustomPhotoType.Cellar_WishTitle, CustomPhotoType.Cellar_WishContent });
                item.WishTitleImg = photos_3d.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishTitle)?.Url;
                item.WishContentImg = photos_3d.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishContent)?.Url;
            }

            var key = $"{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
            var bottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
            item.BottleType = bottleType ?? BottleType.liquor.ToString();
            if (prePhotos.ContainsKey(key))
            {
                item.Photo = CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key], bottleType, item.Photo);
            }
        }

        private void GetCustomizeByOrder(GiftDetailResponse item, WineCellar wineCellar, CustomOrder cOrder, CustomOrderDetail cOrderDetail)
        {
            List<OrderCustomizeDetail> customizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(wineCellar.COrderID, wineCellar.COrderDetailID);
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(wineCellar.MallID, customizeList);
            var wineLable = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            item.WineLabelName = wineLable != null ? wineLable.Property2 : "";
            item.WineLabelPhoto = wineLable != null ? wineLable.Photo1 : "";

            var wineLableBack = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            item.WineLabelBackPhoto = wineLableBack != null ? wineLableBack.Photo1 : "";
            //获取3D图片相关合成图
            if (cOrder.ActType == ActTypeEnum.Creation)
            {
                var wishes = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                item.WishTitleImg = wishes?.Photo1 ?? "";
                item.WishContentImg = wishes?.Photo2 ?? "";
            }
            else
            {
                var photos_3d = CustomPhotoBusiness.GetInstance.GetPhotos(cOrderDetail.MallID, cOrderDetail.ID, new List<CustomPhotoType> { CustomPhotoType.Order_WishContent, CustomPhotoType.Order_WishTitle });
                item.WishTitleImg = photos_3d.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishTitle)?.Url;
                item.WishContentImg = photos_3d.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishContent)?.Url;
            }
            var bottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
            item.BottleType = bottleType ?? BottleType.liquor.ToString();
            var key = $"{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
            if (prePhotos.ContainsKey(key))
            {
                var wineBody = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();
                item.Photo = CustomOrderInfoService.GetInstance.GetPrePhoto(prePhotos[key], wineBody.Property4, item.Photo);
            }
        }

        /// <summary>
        /// 接收转赠
        /// </summary>
        /// <returns></returns>
        public ResponseModel ReceiveGift(GiftBaseRequest request, long uid)
        {
            var result = new ResponseModel();

            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                result.Code = Code.CodeEnum.UserTokenError;
                result.Message = "用户信息未获取";
                return result;
            }

            var userName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);
            var avator = user?.Avatar;

            var giftRecord = GiftBusiness.GetInstance.GetByID(request.ID);
            if (giftRecord == null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未找到对应转赠信息";
                return result;
            }
            var wineCellar = WineCellarBusiness.GetInstance.getByID(giftRecord.CellarID, request.MallID, giftRecord.UID);
            if (wineCellar == null || wineCellar.CellarStatus == CellarStatus.Invalid)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "未找到酒窖信息，请刷新重试";
                return result;
            }
            if (giftRecord.GiftStatus == GiftStatus.Received || giftRecord.GiftStatus == GiftStatus.Canceled)
            {
                result.Code = CodeEnum.Error;
                result.Message = "抱歉，该赠礼已被领取或取消转赠";
                return result;
            }
            if (wineCellar.UID == uid)
            {
                result.Code = CodeEnum.Error;
                result.Message = "无法领取自己转赠的美酒哦";
                return result;
            }
            if (wineCellar.RecycleTime <= DateTime.Now)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前转赠不存在";
                return result;
            }
            //用户转赠锁
            bool lockedForce = GiftBusiness.GetInstance.Lock(giftRecord.ID);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "当前正在进行转赠操作，请勿重复提交";
                return result;
            }

            //领取
            GiftBusiness.GetInstance.Receive(giftRecord.ID, uid, userName, avator);

            //生成一个新的酒窖记录
            var newCellar = initNewWineCellar(wineCellar, giftRecord.ID, uid, userName, user.Mobile, giftRecord.Quantity);

            //若确认转赠后，更新酒窖记录
            UpdateWineCellar(wineCellar, giftRecord);

            //订单商品明细酒窖绑定关系 调整
            var orderSkuList = WineCellarBusiness.GetInstance.GetUsableOrderSkus(wineCellar.MallID, wineCellar.ID, wineCellar.COrderID, wineCellar.COrderDetailID, giftRecord.Quantity);

            WineCellarBusiness.GetInstance.UpdateOrderSkuStatus(orderSkuList.Select(x => x.ID).ToList(), newCellar.ID, uid, userName);

            //GiftBusiness.GetInstance.InsertTask(orderSkuList, giftRecord.MallID, giftRecord.ShopID, (int)CustomOrderSkuStatus.Grant, (int)CustomOrderSkuStatus.Completed, "转赠领取", uid, userName);
            //释放锁
            GiftBusiness.GetInstance.ReleaseLock(giftRecord.ID);
            return result;
        }

        /// <summary>
        /// 更新酒窖状态
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="giftRecord"></param>
        private void UpdateWineCellar(WineCellar wineCellar, GiftRecord giftRecord)
        {
            //酒窖还有寄存的酒 不做调整
            if (wineCellar.Quantity > 0) { return; }
            var giftRecords = GiftBusiness.GetInstance.GetGiftRecord(wineCellar.ID);
            //还有待接受转赠的 不做调整
            if (giftRecords.Count(x => x.ID != giftRecord.ID && x.GiftStatus == GiftStatus.Request) > 0) { return; }
            var deliveryDetails = WineCellarBusiness.GetInstance.GetCellarDeliveryDetails(wineCellar.ID, wineCellar.MallID);
            if (deliveryDetails.Count(x => x.DeliveryStatus == CDeliveryStatus.SendingGoods || x.DeliveryStatus == CDeliveryStatus.SendGoods) > 0) { return; }

            CellarStatus cellarStatus = CellarStatus.Send;
            //表示全部转赠 则 酒窖状态需要变成已转赠
            if (deliveryDetails.Count() == 0)
            {
                cellarStatus = CellarStatus.Gifted;
            }
            WineCellarBusiness.GetInstance.WineCelarCompleted(wineCellar, cellarStatus);

        }

        /// <summary>
        /// 接受转赠后生成新的转赠记录
        /// </summary>
        /// <param name="parentWineCellar"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <param name="quantity"></param>
        private WineCellar initNewWineCellar(WineCellar parentWineCellar, long giftId, long uid, string userName, string mobile, int quantity)
        {
            //需要更新的字段
            WineCellar newCellar = ModelConverter.ConvertObject<WineCellar, WineCellar>(parentWineCellar);
            var cellarNo = AutoIncrementedBusiness.GetInstance.GetCellarNo(parentWineCellar.MallID);
            newCellar.CellarNo = cellarNo;
            newCellar.UID = uid;
            var cellarStatus = CellarStatus.Depositing;
            if (parentWineCellar.CellarStatus == CellarStatus.Customing || parentWineCellar.CellarStatus == CellarStatus.UnDeposit)
            {
                cellarStatus = parentWineCellar.CellarStatus;
            }
            newCellar.CellarStatus = cellarStatus;
            newCellar.IsGift = true;
            newCellar.Quantity = quantity;
            newCellar.UserName = userName;
            newCellar.Mobile = mobile;
            newCellar.Creator = userName;
            newCellar.CreatorID = uid;
            newCellar.Updator = userName;
            newCellar.UpdatorID = uid;
            newCellar.CreateTime = DateTime.Now;
            newCellar.UpdateTime = DateTime.Now;
            newCellar.ParentCellars = newCellar.ParentCellars ?? new List<ParentCellar>();
            newCellar.ParentCellars.Add(new ParentCellar
            {
                CellarID = parentWineCellar.ID,
                CreateTime = DateTime.Now,
                DepositID = parentWineCellar.DepositID,
                DepositName = parentWineCellar.DepositName,
                DUniqueID = parentWineCellar.DUniqueID,
                SourceType = 1
            });

            WineCellarBusiness.GetInstance.InsertNewCellar(newCellar);
            SaveCellarCustomizeByGift(newCellar, giftId, uid, userName);
            return newCellar;
        }


        /// <summary>
        /// 保存酒窖单定制信息
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="giftId"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        private void SaveCellarCustomizeByGift(WineCellar wineCellar, long giftId, long uid, string userName)
        {
            var customizeList = WineCellarBusiness.GetInstance.GetCellarCustomizeDetail(wineCellar.MallID, giftId, CustomizeDetailTypeEnum.Gift);

            if (customizeList.Count == 0)
            {
                return;
            }
            var cellarCustomizeList = SaveByCellar(wineCellar, giftId, uid, userName, customizeList);

            WineCellarBusiness.GetInstance.SaveCellarCustomizeDetail(cellarCustomizeList);
        }

        private void SaveByOrder(WineCellar wineCellar, long uid, string userName, List<CellarCustomizeDetail> cellarCustomizeList)
        {
            List<OrderCustomizeDetail> orderCustomizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(wineCellar.COrderID, wineCellar.COrderDetailID);
            foreach (var item in orderCustomizeList)
            {
                var cellarCustomize = ModelConverter.ConvertObject<OrderCustomizeDetail, CellarCustomizeDetail>(item);
                cellarCustomize.RID = 0;
                cellarCustomize.ID = 0;
                cellarCustomize.CellarID = wineCellar.ID;
                cellarCustomize.DetailType = CustomizeDetailTypeEnum.Cellar;
                cellarCustomize.CreateTime = DateTime.Now;
                cellarCustomize.UpdateTime = DateTime.Now;
                cellarCustomize.Creator = userName;
                cellarCustomize.Updator = userName;
                cellarCustomize.CreatorID = uid;
                cellarCustomize.UpdatorID = uid;
                cellarCustomizeList.Add(cellarCustomize);
            }

            var photos = CustomPhotoBusiness.GetInstance.GetPhotos(wineCellar.MallID, wineCellar.COrderDetailID, new List<CustomPhotoType> { CustomPhotoType.Order_WishTitle, CustomPhotoType.Order_WishContent });
            var customPhotos = new List<CustomPhoto>();
            foreach (var item in photos)
            {
                item.ID = 0;
                item.Type = item.Type == CustomPhotoType.Order_WishTitle ? CustomPhotoType.Cellar_WishTitle : CustomPhotoType.Cellar_WishContent;
                item.RID = wineCellar.ID;
                item.CreateTime = DateTime.Now;
                customPhotos.Add(item);
            }
            CustomPhotoBusiness.GetInstance.InsertBatch(customPhotos);
        }

        private List<CellarCustomizeDetail> SaveByCellar(WineCellar wineCellar, long giftId, long uid, string userName, List<CellarCustomizeDetail> customizeList)
        {
            var cellarCustomizeList = new List<CellarCustomizeDetail>();
            foreach (var item in customizeList)
            {
                item.RID = 0;
                item.ID = 0;
                item.CellarID = wineCellar.ID;
                item.DetailType = CustomizeDetailTypeEnum.Cellar;
                item.CreateTime = DateTime.Now;
                item.UpdateTime = DateTime.Now;
                item.Creator = userName;
                item.Updator = userName;
                item.CreatorID = uid;
                item.UpdatorID = uid;
                cellarCustomizeList.Add(item);
            }

            var photos = CustomPhotoBusiness.GetInstance.GetPhotos(wineCellar.MallID, giftId, new List<CustomPhotoType> { CustomPhotoType.Gift_WishTitle, CustomPhotoType.Gift_WishContent });
            var customPhotos = new List<CustomPhoto>();
            foreach (var item in photos)
            {
                item.ID = 0;
                item.Type = item.Type == CustomPhotoType.Gift_WishTitle ? CustomPhotoType.Cellar_WishTitle : CustomPhotoType.Cellar_WishContent;
                item.RID = wineCellar.ID;
                item.CreateTime = DateTime.Now;
                customPhotos.Add(item);
            }
            CustomPhotoBusiness.GetInstance.InsertBatch(customPhotos);
            return cellarCustomizeList;
        }


        /// <summary>
        /// 获取转赠记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GiftRecordSModel>> GetGiftRecords(GetCellarDetailRequest request)
        {
            var response = new ResponseModel<List<GiftRecordSModel>>()
            {
                Data = new List<GiftRecordSModel>()
            };

            var items = GiftBusiness.GetInstance.GetGiftRecord(request.ID);

            if (items != null && items.Count > 0)
            {
                response.Data = ModelConverter.ConvertObject<List<GiftRecord>, List<GiftRecordSModel>>(items);

                foreach (GiftRecordSModel sModel in response.Data)
                {
                    sModel.GiftStatusDesc = sModel.GiftStatus.GetDescription();
                }
            }
            return response;
        }

        /// <summary>
        /// 取消转赠
        /// </summary>
        /// <returns></returns>
        public ResponseModel Cancel(GiftBaseRequest request, long uid)
        {
            var result = new ResponseModel();

            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            var userName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);
            if (request.ID <= 0)
            {
                return ResponseModel.Error(CodeEnum.ParameterError, "参数错误");
            }
            GiftRecord giftRecord = GiftBusiness.GetInstance.GetByID(request.ID);
            //if (request.CellarID.HasValue)
            //{
            //    giftRecord = GiftBusiness.GetInstance.GetByCellarID(request.MallID, request.CellarID.Value, uid);
            //}
            //else
            //{
            //    giftRecord = GiftBusiness.GetInstance.GetByID(request.ID);
            //}

            if (giftRecord == null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未找到对应转赠信息";
                return result;
            }
            var wineCellar = WineCellarBusiness.GetInstance.getByID(giftRecord.CellarID, request.MallID, uid);
            if (wineCellar == null || wineCellar.CellarStatus == CellarStatus.Invalid)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "未找到酒窖信息，请刷新重试";
                return result;
            }

            if (giftRecord.GiftStatus == GiftStatus.Received)
            {
                result.Code = CodeEnum.Error;
                result.Message = "已转赠成功";
                return result;
            }
            //用户转赠锁
            bool lockedForce = GiftBusiness.GetInstance.Lock(uid);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "当前正在进行转赠操作，请勿重复提交";
                return result;
            }

            //修改转赠记录状态
            GiftBusiness.GetInstance.Cancel(giftRecord.ID, uid, userName);

            CellarStatus? cellarStatus = null;
            if (wineCellar.CellarStatus == CellarStatus.Gifted || wineCellar.CellarStatus == CellarStatus.Gifting
                || wineCellar.CellarStatus == CellarStatus.Send || wineCellar.CellarStatus == CellarStatus.Transfered
                || wineCellar.CellarStatus == CellarStatus.UnSend)
            {
                cellarStatus = CellarStatus.Customing;
            }
            //还原转赠数量
            WineCellarBusiness.GetInstance.OperatingQuantity(wineCellar.ID, giftRecord.Quantity, null, cellarStatus);

            //订单商品明细占用调整
            //var orderSkuList = WineCellarBusiness.GetInstance.GetUsableOrderSku(wineCellar.MallID, wineCellar.ID, wineCellar.COrderID, wineCellar.COrderDetailID, giftRecord.Quantity, CustomOrderSkuStatus.Grant);
            //WineCellarBusiness.GetInstance.UpdateOrderSkuStatus(orderSkuList.Select(x => x.ID).ToList(), CustomOrderSkuStatus.Completed, uid, userName);
            //GiftBusiness.GetInstance.InsertTask(orderSkuList, giftRecord.MallID, giftRecord.ShopID, (int)CustomOrderSkuStatus.Grant, (int)CustomOrderSkuStatus.Completed, "转赠取消", uid, userName);
            //释放锁
            GiftBusiness.GetInstance.ReleaseLock(uid);
            return result;
        }

        /// <summary>
        /// 更新转赠记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel UpdateGiftRecord(GiftUpdRequest request, long uid)
        {
            var result = new ResponseModel();
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.SubTitle))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误,请输入转赠内容";
                return result;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            var userName = user.NickName;
            GiftRecord giftRecord = GiftBusiness.GetInstance.GetByID(request.GiftID);
            if (giftRecord == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误,未找到对应转赠信息";
                return result;
            }
            if (giftRecord.UID != uid)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "参数错误,未找到正确的转赠信息";
                return result;
            }

            if (giftRecord.GiftStatus == GiftStatus.Received)
            {
                result.Code = CodeEnum.Error;
                result.Message = "已转赠成功";
                return result;
            }


            if (giftRecord.GiftStatus == GiftStatus.Canceled)
            {
                result.Code = CodeEnum.Error;
                result.Message = "转赠已取消";
                return result;
            }
            //用户转赠锁
            bool lockedForce = GiftBusiness.GetInstance.Lock(uid);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "当前正在进行转赠操作，请勿重复提交";
                return result;
            }

            var entity = GiftBusiness.GetInstance.UpdateGiftRecord(giftRecord.ID, giftRecord.MallID, request.Title, request.SubTitle, uid, userName);
            if (entity == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "更新失败，请刷新后重试";
            }
            //释放锁
            GiftBusiness.GetInstance.ReleaseLock(uid);
            return result;
        }


    }
}
