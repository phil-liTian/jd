using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1
{
    /// <summary>
    /// 微信领取列表返回
    /// </summary>
    public class WXReceiveListModel
    {
        /// <summary>
        /// ID（冻结表）
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 是否已经领取
        /// </summary>
        public bool IsReceived { get; set; }

        /// <summary>
        /// 标识
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// 券数据列表
        /// </summary>
        public List<WXCouponRecordEntity> RefCouponRecordList { get; set; }
    }
}
