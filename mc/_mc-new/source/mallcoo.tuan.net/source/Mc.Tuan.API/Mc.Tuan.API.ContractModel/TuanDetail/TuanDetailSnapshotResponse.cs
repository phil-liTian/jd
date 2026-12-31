using Mc.Tuan.API.ContractModel.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    public class TuanDetailSnapshotModel
    {
        /// <summary>
        /// 团购
        /// </summary>
        public TuanDetailDto Tuan { get; set; }
        /// <summary>
        /// 商品集合
        /// </summary>
        public List<TuanGoodsDto> TuanGoods { get; set; }
        /// <summary>
        /// 使用新支付流程
        /// </summary>
        public bool NewPay { get; set; }
    }
    /// <summary>
    /// 团购详情快照响应
    /// </summary>
    public class TuanDetailSnapshotResponse : ResponseModel<TuanDetailSnapshotModel>
    {
    }
}
