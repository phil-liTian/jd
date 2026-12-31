using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 我领取的优惠券
    /// </summary>
    public class CouponService
    {
        /// <summary>
        /// 我的券仓储
        /// </summary>
        private readonly CouponRepo couponRepo;

        public CouponService(CouponRepo couponRepo)
        {
            this.couponRepo = couponRepo;
        }

        /// <summary>
        /// 领取优惠券
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="nickName"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        //public async Task<ResponseModel<bool>> CouponInsert(CouponRequest request,long uid,string uName,string nickName,string cardNo,string mobile)
        //{
        //    var result = new ResponseModel<bool>();
        //    if(request==null || request.MallID==0 || request.PromotionID==0 || request.RefID==0 || uid==0)
        //    {
        //        result.Code = CodeEnum.Error.GetValue();
        //        result.Message = CodeEnum.Error.GetDesc();
        //        return result;
        //    }
        //    //领券之后  判断是否达到每日上限

        //   var couponSync= Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponSync_Lapp(request.MallID, request.PromotionID, uid, uName, nickName, cardNo, mobile, CardVoucher.Enum.OPType.Lapp, CardVoucher.Enum.ReceiveState.NotReceive);
        //    if (couponSync.Code == CardVoucher.Enum.Code.Success)
        //    {
        //        result.Data = true;
        //    }
        //    else
        //    {
        //        result.Data = false;
        //        result.Message = couponSync.Message;
        //    }
        //    return result;
        //}
        #region 数据转换
        ///// <summary>
        ///// 数据转换
        ///// </summary>
        ///// <param name="request">传递参数</param>
        ///// <param name="uid">用户ID</param>
        ///// <returns></returns>
        //public Coupon GetData(CouponRequest request,long uid)
        //{
        //    return new Coupon()
        //    {
        //        CreateTime = DateTime.Now,
        //        MallID = request.MallID,
        //        PromotionID = request.PromotionID,
        //        PromotionName = request.PromotionName,
        //        RefID = request.RefID,
        //        UID = uid
        //    };
        //}
        #endregion

    }
}
