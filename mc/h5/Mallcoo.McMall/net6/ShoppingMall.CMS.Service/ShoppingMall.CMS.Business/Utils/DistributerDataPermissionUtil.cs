using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Distribution;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Utils
{
    /// <summary>
    /// 分销相关敏感字段过滤
    /// </summary>
    public static class DistributerDataPermissionUtil
    {
        /// <summary>
        /// 分销员列表
        /// </summary>
        /// <param name="distributer"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <param name="isMc"></param>
        /// <returns></returns>
        public static Distributer DesensitizeFilter(this Distributer distributer, CMSUserSModel cmsUser, bool isExport = false, bool isMc = false)
        {

            //猫管家不做处理
            if (isMc)
            {
                return distributer;
            }
            if (!DataPermissionUtil.CheckDesensitize(cmsUser, isExport))
            {
                return distributer;
            }
            distributer.Distributor = DataPermissionUtil.GetDesensitizeForNickName(cmsUser, distributer.Distributor, isExport);
            distributer.Mobile = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, distributer.Mobile, isExport);
            return distributer;
        }

        /// <summary>
        /// 分销员列表
        /// </summary>
        /// <param name="distributer"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <param name="isMc"></param>
        /// <returns></returns>
        public static DistributerModel DesensitizeFilter(this DistributerModel distributer, CMSUserSModel cmsUser, bool isExport = false, bool isMc = false) {

            //猫管家不做处理
            if (isMc)
            {
                return distributer;
            }
            if (!DataPermissionUtil.CheckDesensitize(cmsUser, isExport))
            {
                return distributer;
            }
            distributer.Distributor= DataPermissionUtil.GetDesensitizeForNickName(cmsUser, distributer.Distributor, isExport);
            distributer.Mobile= DataPermissionUtil.GetDesensitizeForMobile(cmsUser, distributer.Mobile, isExport);
            return distributer;
        }
        /// <summary>
        /// 分销订单明细
        /// </summary>
        /// <param name="distributer"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <param name="isMc"></param>
        /// <returns></returns>
        public static DisOrderDetailModel DesensitizeFilter(this DisOrderDetailModel distributer, CMSUserSModel cmsUser, bool isExport = false, bool isMc = false) {

            //猫管家不做处理
            if (isMc)
            {
                return distributer;
            }
            if (!DataPermissionUtil.CheckDesensitize(cmsUser, isExport))
            {
                return distributer;
            }
            distributer.Distributor= DataPermissionUtil.GetDesensitizeForNickName(cmsUser, distributer.Distributor, isExport);
            distributer.UserMobile= DataPermissionUtil.GetDesensitizeForMobile(cmsUser, distributer.UserMobile, isExport);
            distributer.DistributerMobile= DataPermissionUtil.GetDesensitizeForMobile(cmsUser, distributer.DistributerMobile, isExport);
            return distributer;
        }

        /// <summary>
        /// 分销参与用户
        /// </summary>
        /// <param name="distributer"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <param name="isMc"></param>
        /// <returns></returns>
        public static DistributionCustomer DesensitizeFilter(this DistributionCustomer distributer, CMSUserSModel cmsUser, bool isExport = false, bool isMc = false) {

            //猫管家不做处理
            if (isMc)
            {
                return distributer;
            }
            if (!DataPermissionUtil.CheckDesensitize(cmsUser, isExport))
            {
                return distributer;
            }
            distributer.UserName = DataPermissionUtil.GetDesensitizeForNickName(cmsUser, distributer.UserName, isExport);
            distributer.Mobile = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, distributer.Mobile, isExport);
            return distributer;
        } 
       
    }
}
