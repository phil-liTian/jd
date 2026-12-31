using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.RefundOrder
{
    public  class GiftRefundOrderLogModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        #region 退单基本信息
        /// <summary>
        /// 商场MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 帐户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        public long RefundID { get; set; }

        /// <summary>
        /// 退单订单号
        /// </summary>
        public string RefundNo { get; set; }
        #endregion
        #region 客服台记录
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long? OperatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        #endregion

        /// <summary>
        /// 说明
        /// </summary>
        public string OperationDesc { get; set; }

        /// <summary>
        /// 第三方接口操作日志
        /// </summary>
        public string ThirdLog { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
