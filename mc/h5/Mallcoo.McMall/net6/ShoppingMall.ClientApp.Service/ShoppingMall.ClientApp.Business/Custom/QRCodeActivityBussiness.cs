using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using MongoDB.Driver;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 私定二维码活动
    /// </summary>
    public class QRCodeActivityBussiness
    {

        #region GetInstance
        private static Lazy<QRCodeActivityBussiness> _instance = new Lazy<QRCodeActivityBussiness>(() => new QRCodeActivityBussiness());

        public static QRCodeActivityBussiness Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private QRCodeActivityBussiness() { }

        #endregion

        #region 仓储

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        OrderRepository_Redis rep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 私定二维码 生成记录
        /// </summary>
        QRRecordRepository qrRecordRep => RepositoryContainer.Resolve<QRRecordRepository>();

        #endregion


        /// <summary>
        /// 私定活动用户领取
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="openID"></param>
        /// <param name="qrRecord"></param>
        /// <returns></returns>
        public Result UserReceive(long uid,string openID, QRRecord qrRecord) {
            var result = new Result();
            var user = UserBusiness.GetInstance.GetByUID(uid, qrRecord.MallID);
            bool locked = rep_Redis.LockeTake(0, $"{qrRecord.UniqueCode}_UserReceiveCoupon");
            if (!locked)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "正在领取,请稍后";
                return result;
            }
            var userList = new List<SendCoupon_UserInfo>();
            userList.Add(new SendCoupon_UserInfo
            {
                PICMID = qrRecord.PutID,
                TraceID = Guid.NewGuid().ToString(),
                UserID = uid,
                UserRefID = openID
            });
            var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCouponSync(new SendCouponParam
            {
                IsAllSuccess = false,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                MallID = qrRecord.MallID,
                ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                UserList = userList
            });
            if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && couponResponse.Data.Count > 0)
            {
                //领券成功
                qrRecordRep.UpdateOne(x => x.ID == qrRecord.ID, x => x.Set(t => t.ReceiveUID, uid).Set(t=>t.Receiver, user.NickName)
                     .Set(t => t.RecordStatus, Enum.Custom.QRRecordStatus.Receive).Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                //解除并发锁
                rep_Redis.LockRelease(0, $"{qrRecord.UniqueCode}_UserReceiveCoupon");
                result.Code = Code.CodeEnum.Error;
                result.Message = "领取失败";
            }
            //解除并发锁
            rep_Redis.LockRelease(0, $"{qrRecord.UniqueCode}_UserReceiveCoupon");
            return result;
        }
    }
}
