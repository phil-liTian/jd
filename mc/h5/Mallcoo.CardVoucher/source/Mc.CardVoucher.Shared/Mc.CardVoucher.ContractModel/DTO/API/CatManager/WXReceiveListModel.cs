using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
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
        public List<RefCouponRecord> RefCouponRecordList { get; set; }

    }
    /// <summary>
    /// 返回的券信息
    /// </summary>
    public class RefCouponRecord
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 券模板副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 领取状态描述
        /// </summary>
        public string WXReceiveStateDesc { get; set; }

        /// <summary>
        /// 券选择张数量
        /// </summary>
        public int PutCount { get; set; }

        /// <summary>
        /// 券有效期
        /// </summary>
        public string CouponDesc { get; set; }
    }

}
