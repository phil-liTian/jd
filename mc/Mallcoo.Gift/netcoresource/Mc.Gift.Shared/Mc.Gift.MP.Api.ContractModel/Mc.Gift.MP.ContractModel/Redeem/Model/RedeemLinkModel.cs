using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Model
{
    public  class RedeemLinkModel
    {
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
        /// <summary>
        /// 游客可兑换
        /// </summary>
        public bool IsSuitVisitor { get; set; }
    }
}
