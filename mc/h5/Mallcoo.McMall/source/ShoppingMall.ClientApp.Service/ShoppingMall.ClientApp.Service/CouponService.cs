using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 提货券
    /// </summary>
    public class CouponService
    {
        /// <summary>
        /// 提货券
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public CouponResponse Get(long oid, long mallID)
        {
            //获取该订单的提货券信息
            DeliveryCoupon detail = CouponBusiness.GetInstance.Get(oid);
            CouponResponse data = new CouponResponse();
            data.Coupon = ModelConverter.ConvertObject<DeliveryCoupon, DeliveryCouponSModel>(detail);

            //获取该提货券对应的订单总金额和总积分
            var order = OrderBusiness.GetInstance.Get(oid);
            if (order != null)
            {
                data.Coupon.TotalPrice = order.TotalPrice3;
                data.Coupon.TotalPoint = order.TotalPoints3;
                //获取当前订单的支付方式
                data.Coupon.PayType = order.PayType;
                data.Coupon.MemberPay = order.MemberPay;
            }
            //分割提货券验证码
            data.Coupon.VCode_Split = StringUtility.SplitVRCode(data.Coupon.VCode, 4);
            //拼接能被猫管家核销的完整路径的验证码
            data.Coupon.VCode_href = System.Web.HttpUtility.UrlEncode(StringUtility.QrCodeContent(data.Coupon.VCode, mallID: mallID));

            #region 获取当前提货券对应的订单详情
            List<OrderDetailSModel> orderDetailList = OrderBusiness.GetInstance.GetActiveOrderDetailByOrderID(oid);
            if (orderDetailList == null)
            {
                return data;
            }
            data.OrderDetailSModelList = orderDetailList;

            //获取其拥有的所有商品的商品图片
            var productIdList = orderDetailList.Select(x => x.ProductID);
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIdList, PhotoType.ProductPhoto);

            foreach (var oDetail in data.OrderDetailSModelList)
            {
                //订单的产品图片
                Photo photo = photoList.Where(x => x.RID == oDetail.ProductID).FirstOrDefault();
                if (photo != null)
                {
                    oDetail.ProductPhoto = ImageUtility.GetPhotoUrl(photo.Url);
                }
            }
            #endregion

            return data;
        }
    }
}
