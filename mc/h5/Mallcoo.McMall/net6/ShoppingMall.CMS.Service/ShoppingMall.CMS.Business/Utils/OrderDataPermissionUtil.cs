using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;

namespace ShoppingMall.CMS.Business.Utils
{
    /// <summary>
    /// 订单表 数据权限控制
    /// </summary>
    public static class OrderDataPermissionUtil
    {

        /// <summary>
        /// 订单数据脱敏
        /// </summary>
        /// <param name="order"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <param name="isMc">是否为猫管家</param>
        public static Order DesensitizeFilter(this Order order, CMSUserSModel cmsUser, bool isExport = false, bool isMc = false)
        {
            //猫管家不做处理
            if (isMc)
            {
                return order;
            }
            if (!DataPermissionUtil.CheckDesensitize(cmsUser, isExport))
            {
                return order;
            }
            order.HomeAddress = DataPermissionUtil.GetDesensitizeForAddr(cmsUser, order.Address(), isExport: isExport);
            order.Mobile = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, order.Mobile, isExport: isExport);
            order.UserName = DataPermissionUtil.GetDesensitizeForNickName(cmsUser, order.UserName, isExport: isExport);
            order.IdentityName = DataPermissionUtil.GetDesensitizeForName(cmsUser, order.IdentityName, isExport: isExport);
            order.IdentityNo = DataPermissionUtil.GetDesensitizeForIdCard(cmsUser, order.IdentityNo, isExport: isExport);
            order.Receiver = DataPermissionUtil.GetDesensitizeForName(cmsUser, order.Receiver, isExport: isExport);
            order.ReceiverPhone = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, order.ReceiverPhone, isExport: isExport);
            order.ReceiveAddress = DataPermissionUtil.GetDesensitizeForAddr(cmsUser, order.ReceiveAddress, isExport: isExport);
            order.SendAddress = DataPermissionUtil.GetDesensitizeForAddr(cmsUser, order.SendAddress, isExport: isExport);
            return order;
        }

        /// <summary>
        /// 线上发货信息
        /// </summary>
        /// <param name="onlineDelivery"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <returns></returns>
        public static OrderOnlineDelivery DesensitizeFilter(this OrderOnlineDelivery onlineDelivery, CMSUserSModel cmsUser, bool isExport = false)
        {
            if (!DataPermissionUtil.CheckDesensitize(cmsUser, isExport))
            {
                return onlineDelivery;
            }
            onlineDelivery.FromMobile = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, onlineDelivery.FromMobile, isExport: isExport);
            onlineDelivery.Address = DataPermissionUtil.GetDesensitizeForAddr(cmsUser, onlineDelivery.Address, isExport: isExport);
            onlineDelivery.FromUser = DataPermissionUtil.GetDesensitizeForName(cmsUser, onlineDelivery.Address, isExport: isExport);
            return onlineDelivery;
        }

        /// <summary>
        /// 提货券列表
        /// </summary>
        /// <param name="deliveryCoupon"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <returns></returns>
        public static DeliveryCouponMv DesensitizeFilter(this DeliveryCouponMv deliveryCoupon, CMSUserSModel cmsUser, bool isExport = false)
        {
            deliveryCoupon.UMobile = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, deliveryCoupon.UMobile, isExport: isExport);
            deliveryCoupon.UName = DataPermissionUtil.GetDesensitizeForNickName(cmsUser, deliveryCoupon.UName, isExport: isExport);
            return deliveryCoupon;
        }

        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <returns></returns>
        public static Comment DesensitizeFilter(this Comment comment, CMSUserSModel cmsUser, bool isExport = false)
        {
            comment.NickName = DataPermissionUtil.GetDesensitizeForNickName(cmsUser, comment.NickName, isExport: isExport);
            return comment;
        }
    }
}
