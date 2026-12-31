using Mc.Coupon.Weixin.Enum.ConponCenter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.MQService.Model
{
    /// <summary>
    /// 上传已核销券信息处理
    /// </summary>
    public class UploadCouponUseModel : UploadCardVoucherUseStatuModel
    {
        /// <summary>
        /// 商场名称【必传】
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 核销商户ID【商户核销时必填】
        /// </summary>
        public long UseShopID { get; set; }

        /// <summary>
        /// 核销商户名称【商户核销时必填】
        /// </summary>
        public string UseShopName { get; set; }

        /// <summary>
        /// 核销来源【必传】【券中心约定ChangeChannel传29】
        /// </summary>
        public int ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必传】【券中心约定ChangeChanne传10】
        /// </summary>
        public int ChangePlatform { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 核销人ID【必传】
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 核销人名称【必传】
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// POS机编号【选填】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【选填】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【选填】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人【选填】
        /// </summary>
        public string ThirdOperator { get; set; }
    }
}