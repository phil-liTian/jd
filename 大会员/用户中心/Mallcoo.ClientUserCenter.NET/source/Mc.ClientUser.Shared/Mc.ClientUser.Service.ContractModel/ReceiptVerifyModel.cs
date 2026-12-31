using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 提交众包审核单
    /// </summary>
    public class AddReceiptVerifyRecordRequest : RequestModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 拍照积分记录关联ID
        /// </summary>
        public long PosTicketBonusID { get; set; }
        /// <summary>2019/6/18
        /// 审核结束时间
        /// </summary>
        public DateTime? ApprovedEndTime { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary> 
        public ReceiptVerifyStatus ReceiptVerifyStatus { get; set; }
        /// <summary>
        /// 是否复审单
        /// </summary>
        public bool IsReVerify { get; set; }

        #region 单据信息
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }
        /// <summary>
        /// 猫酷众包-回复类型(驳回)
        /// </summary>
        public Enum.RVReplyMaxType RVReplyMaxType { get; set; }
        #endregion
    }
}
