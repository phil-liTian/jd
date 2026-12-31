using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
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
        /// 是否全部领取成功（结合IsReceived使用）（true：全部成功，false：部分成功）
        /// </summary>
        public bool IsAllSuccess { get; set; }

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
