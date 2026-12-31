using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.Taskz.Donation
{
    /// <summary>
    /// 转赠消息通知Model
    /// </summary>
    public class DonationNotifyModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 转赠标识号（全表唯一，GUID）
        /// </summary>
        public string DonationNo { get; set; }

        /// <summary>
        /// 券ID[CardVoucherInfo.ID]
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 赠与人UID
        /// </summary>
        public long BestowUserID { get; set; }

        /// <summary>
        /// 受赠人UID
        /// </summary>
        public long AcceptUserID { get; set; }

        /// <summary>
        /// 受赠领取时间
        /// </summary>
        public DateTime AcceptTime { get; set; }
    }
}
