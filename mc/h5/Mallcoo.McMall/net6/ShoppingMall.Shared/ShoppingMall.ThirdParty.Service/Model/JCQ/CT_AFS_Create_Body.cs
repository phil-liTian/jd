using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class CT_AFS_Create_Body
    {
        /// <summary>
        /// 渠道服务单申请单号
        /// </summary>
        public string channelAfsApplyId { get; set; }

        /// <summary>
        /// 京东服务单申请单号
        /// </summary>
        public long afsApplyId { get; set; }

        /// <summary>
        /// 京东服务单号
        /// </summary>
        public long afsServiceId { get; set; }

        public long skuId { get; set; }

        public string skuName { get; set; }

        public int afsType { get; set; }

        /// <summary>
        /// 渠道订单号
        /// </summary>
        public string channelOrderId { get; set; }
    }
}
