using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.McOpenAPI
{
    public class APIUrls
    {
        /// <summary>
        /// 根据手机号获取会员卡券信息接口
        /// </summary>
        public const string GetUserCouponsByMobile = "Coupon/v1/GetCanUse/ByMobile/";
        /// <summary>
        /// BI事件数据导入
        /// </summary>
        public const string BIEventDataImport = "BI/Event/v1/Data/Import/";
    }
}
