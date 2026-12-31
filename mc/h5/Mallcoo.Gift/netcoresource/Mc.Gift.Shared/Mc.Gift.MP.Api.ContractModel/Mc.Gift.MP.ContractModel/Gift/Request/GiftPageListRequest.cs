using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class GiftPageListRequest : BasePageRequest
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 礼品分类名称
        /// </summary>
        public string CateName { get; set; }
        /// <summary>
        /// 创建时间-查询开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        ///创建时间-查询结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public GiftStatus? Status { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType? PayType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int IsSupportExpress { get; set; } = 0;
        /// <summary>
        /// 是否客服台积分
        /// </summary>
        public bool? IsMPGift { get; set; } = null;
        /// <summary>
        /// 礼品类型
        /// </summary>
        public GiftType? GiftType { get; set; } = null;
    }
}
