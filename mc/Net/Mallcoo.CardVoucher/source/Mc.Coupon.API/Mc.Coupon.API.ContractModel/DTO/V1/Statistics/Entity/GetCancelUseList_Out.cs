using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 撤销核销记录列表（分页） 实体
    /// </summary>
    public class GetCancelUseList_Out
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 券类别
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 撤销核销时间
        /// </summary>
        public DateTime ChangeTime { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
        /// </summary>
        public string OperatorName { get; set; }

    }
}
