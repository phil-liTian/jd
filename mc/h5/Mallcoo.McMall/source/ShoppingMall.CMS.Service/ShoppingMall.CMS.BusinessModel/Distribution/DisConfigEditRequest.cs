using ShoppingMall.Enum.Distribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    public class DisConfigEditRequest
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分销员与客户绑定关系类别（默认不绑定）
        /// </summary>
        public DistributionBindingType BindingType { get; set; }

        /// <summary>
        /// 分销员自购得佣金（true：支持，false：不支持，默认不支持）
        /// </summary>
        public bool SelfBuyingBrokerage { get; set; }
    }
}
