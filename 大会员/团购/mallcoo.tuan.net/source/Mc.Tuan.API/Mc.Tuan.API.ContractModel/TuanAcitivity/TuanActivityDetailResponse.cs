using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 营销活动详情
    /// </summary>
    public class TuanActivityDetailResponse : ResponseModel<TuanActivityDetailModel>
    {

    }


    public class TuanActivityDetailModel
    {
        /// <summary>
        /// 购买机会数量
        /// </summary>
        public int BuyChanceLimit { get; set; }

        /// <summary>
        /// /可用购买机会
        /// </summary>
        public int CanUseBuyChance { get; set; }

        /// <summary>
        /// 是否营销活动购买机会限购
        /// </summary>
        public bool IsBuyChanceLimit { get; set; }

        /// <summary>
        ///营销活动活动标签
        /// </summary>
        public string ActivityTagName { get; set; }

        /// <summary>
        /// 营销活动说明
        /// </summary>
        public string ActivityDes { get; set; }

        /// <summary>
        /// 额外机会说明
        /// </summary>
        public string ExtraChanceDesc { get; set; }

        /// <summary>
        /// 营销活动Id
        /// </summary>
        public long ActivityId { get; set; }
    }
}
