using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 渠道信息
    /// </summary>
    public class QueryPutInChannelModel
    {
        /// <summary>
        /// 投放渠道ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 渠道编号
        /// </summary>
        public string ChannelNo { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 枚举渠道值
        /// </summary>
        public int ChannelEnumValue { get; set; }
    }
}
