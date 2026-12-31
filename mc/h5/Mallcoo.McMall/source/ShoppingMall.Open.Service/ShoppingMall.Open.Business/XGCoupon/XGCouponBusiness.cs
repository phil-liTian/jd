using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Entity.XGCoupon;
using ShoppingMall.Open.Business.Model.XiGuaCoupon;
using ShoppingMall.Open.Business.XKCUN;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.OpenService.Repository.XGCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.XGCoupon
{
    /// <summary>
    /// 西瓜券
    /// </summary>
    public class XGCouponBusiness
    {
        #region GetInstance

        private static Lazy<XGCouponBusiness> _instance = new Lazy<XGCouponBusiness>(() => new XGCouponBusiness());
        public static XGCouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private static XiGuaCouponTaskRepository xiGuaCouponTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<XiGuaCouponTaskRepository>();

        private static XGCouponPutInRepository xGCouponPutInRep => MongoDB.Repository.RepositoryContainer.Resolve<XGCouponPutInRepository>();
        private static XGCouponDetailRepository xGCouponDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<XGCouponDetailRepository>();
        #endregion

        /// <summary>
        /// 核销通知(废弃)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public XGResponse VerifyNotify(XGVerifyNotifyRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.couponNo))
            {
                return new XGResponse
                {
                    code = -1,
                    message = "参数错误"
                };
            }


            var task = new XiGuaCouponTask();
            task.Type = 3;
            task.XiGuaVCode = request.couponNo;
            task.JsonStr = JsonConvert.SerializeObject(request);
            xiGuaCouponTaskRep.Insert(task);
            return new XGResponse();
        }

        /// <summary>
        /// 投放通知(废弃)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public XGResponse PutInNotify(XGPutInNotifyRequest request)
        {
            var entity = new XGCouponPutIn();
            entity.Brand = request.BrandName;
            entity.ExpiredAfterHours = request.ExpiredAfterHours;
            entity.SalePrice = Convert.ToDecimal(string.IsNullOrWhiteSpace(request.CouponAmount) ? "0" : request.CouponAmount);
            entity.ReceiveOfSolo = request.MaxLimitBuy;
            entity.Localtion = request.ShowPosition;
            entity.Stock = request.Stock;
            entity.CardLevel = request.CardList;
            entity.Channel = request.ChannelName;
            entity.CouponCode = request.CouponId;
            entity.CouponName = request.CouponName;
            entity.Desc = request.Description;
            entity.FaceValue = request.CouponFaceValue;
            entity.PutInCode = request.BatchId;
            entity.ReceiveStartTime = Convert.ToDateTime(request.SaleBeginDate);
            entity.ReceiveEndTime = Convert.ToDateTime(request.SaleEndDate);
            entity.ReceiveOfDaily = request.DailyPurchaseLimit;
            entity.IsAllMall = request.MallCodeList == "ALL";
            entity.SaleStartTime = Convert.ToDateTime(request.ShowBeginDate);
            entity.SaleEndTime = Convert.ToDateTime(request.ShowEndDate);
            entity.UseThreshold = request.CouponThreshold;
            entity.VerifyMallList = request.MallCodeList.Split(',').ToList();
            entity.Tips = request.Tips;
            entity.UsePeriod = request.UsePeriod;
            if (!string.IsNullOrWhiteSpace(request.ConsumeStartTime))
            {

                entity.UseStartTime = Convert.ToDateTime(request.ConsumeStartTime);
            }
            if (!string.IsNullOrWhiteSpace(request.ConsumeEndTime))
            {

                entity.UseEndTime = Convert.ToDateTime(request.ConsumeEndTime);
            }
            if (string.IsNullOrWhiteSpace(request.CouponNoList))
            {
                return new XGResponse
                {
                    code = -1,
                    message = "参数错误"
                };
            }
            xGCouponPutInRep.Insert(entity);
            List<XGCouponDetail> couponDetails = new List<XGCouponDetail>();
            var vcodeList = request.CouponNoList.Split(',').ToList();
            foreach (var vcode in vcodeList)
            {
                var detail = new XGCouponDetail();
                detail.XGPutInID = entity.ID;
                detail.VCode = vcode;
                detail.IsFree = entity.SalePrice == 0;
                detail.VerifyMall = request.MallCodeList;
                detail.PutInCode = entity.PutInCode;
                detail.CouponCode = entity.CouponCode;
                couponDetails.Add(detail);
            }
            xGCouponDetailRep.InsertBatch(couponDetails);
            return new XGResponse();
        }
    }


}
