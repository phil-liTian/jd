using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.XGCoupon
{
    public class GetXiGuaCouponConfigDto
    {

        ///<summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 应用appId
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 秘钥
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 西瓜侧映射商场
        /// </summary>
        public string OrganizationRefId { get; set; }

        /// <summary>
        /// 接口请求路径
        /// </summary>
        public string Url { get; set; }
    }
}
