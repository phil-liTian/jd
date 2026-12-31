using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Markting
{
    /// <summary>
    /// 营销活动影响因子
    /// 目前影响因子有开团开始时间和结束时间，库存，未来可能有价格，等等
    /// 注意影响因子不和人有关联，具体的关联逻辑会在确认的时候进行确认
    /// </summary>
    public class GoodsMarktingInfo
    {
        public long TuanId;
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public int? Stock { get; set; }
        /// <summary>
        /// 关键字段，表示当前是否有效
        /// </summary>
        public bool IsActive { get; set; }
        public List<ActivityDetail> ActivityDetailList { get; set; }

        public class ActivityDetail
        {
            public string ActivityTagName { get; set; }
            public string ActivityDesciption { get; set; }
        }
    }
}
