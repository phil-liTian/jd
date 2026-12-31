using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询消费信息
    /// </summary>
    public class QueryConsumeResponse : ResponseModel<QueryConsumeModel>
    {
    }

    public class QueryConsumeModel
    {
        /// <summary>
        /// 消费ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double  Amount { get; set; }

        /// <summary>
        /// 停车券时长
        /// </summary>
        public int Hours { get; set; }

        /// <summary>
        /// 券类别
        /// </summary>
        public string CouponType { get; set; } = "停车券";

        /// <summary>
        /// 券说明
        /// </summary>
        public string CouponExp { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string UsefulTime { get; set; }
    }
}
