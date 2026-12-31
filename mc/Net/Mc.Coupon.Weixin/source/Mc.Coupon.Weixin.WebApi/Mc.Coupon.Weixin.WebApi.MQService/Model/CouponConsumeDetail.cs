using Mc.Coupon.Weixin.Enum.ConponCenter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.MQService.Model
{
    public class CouponConsumeDetail
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 验证码（券平台自己的码）
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券平台类别
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 商场名称【必传】
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 核销来源【必传】
        /// </summary>
        public int ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必传】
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