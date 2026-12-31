using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel
{
    public class ConsumePromotionViewModel
    {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public string PromotionType { get; set; }
        /// <summary>
        /// 优惠规则编码
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 优惠码
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 优惠说明
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double Amount { get; set; }
    }
}
