using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Utils
{
    /// <summary>
    /// 发票 敏感信息脱敏
    /// </summary>
    public static class InvoiceDataPermissionUtil
    {
        /// <summary>
        /// 发票信息 脱敏
        /// </summary>
        /// <param name="invoiceDomain"></param>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <returns></returns>
        public static OrderInvoiceDomain DesensitizeFilter(this OrderInvoiceDomain invoiceDomain, CMSUserSModel cmsUser, bool isExport = false, bool isMc = false)
        {
            //猫管家暂不处理
            if (isMc)
            {
                return invoiceDomain;
            }
            if (!DataPermissionUtil.CheckDesensitize(cmsUser, isExport))
            {
                return invoiceDomain;
            }
            invoiceDomain.Email = DataPermissionUtil.GetDesensitizeForEmail(cmsUser, invoiceDomain.Email, isExport: isExport);
            invoiceDomain.Address = DataPermissionUtil.GetDesensitizeForAddr(cmsUser, invoiceDomain.Address, isExport: isExport);
            invoiceDomain.Receiver = DataPermissionUtil.GetDesensitizeForName(cmsUser, invoiceDomain.Receiver, isExport: isExport);
            invoiceDomain.ReceiverTel = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, invoiceDomain.ReceiverTel, isExport: isExport);
            invoiceDomain.CompanyMobile = DataPermissionUtil.GetDesensitizeForMobile(cmsUser, invoiceDomain.CompanyMobile, isExport: isExport);
            invoiceDomain.CompanyAddress = DataPermissionUtil.GetDesensitizeForAddr(cmsUser, invoiceDomain.CompanyAddress, isExport: isExport);
            return invoiceDomain;
        }
    }
}
