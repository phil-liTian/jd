using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Utils
{
    /// <summary>
    /// 拼团相关敏感字段处理
    /// </summary>
    public static class GroupDataPermissionUtil
    {
        /// <summary>
        /// 拼团订单处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <param name="isMc"></param>
        /// <returns></returns>
        public static GroupOrder DesensitizeFilter(this GroupOrder order, CMSUserSModel cmsUser, bool isExport = false, bool isMc = false)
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

            order.LeaderMobile = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, order.LeaderMobile, isExport);
            order.LeaderName = DataPermissionUtil.GetDesensitizeForNickName(cmsUser, order.LeaderName, isExport);
            return order;
        }

    }
}
