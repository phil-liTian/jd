using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    public class TuanGoodsInfoDto
    {
        /// <summary>
        /// 卡券名
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string ExpDate { get; set; }

        /// <summary>
        /// 剩余数量
        /// </summary>
        public int RemainingCount { get; set; }

        /// <summary>
        /// 总数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 二维码地址
        /// </summary>
        public string ImageUrl { get; set; }

        public string CardVcode { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CardVoucherType { get; set; }

        /// <summary>
        /// 卡券类型简写
        /// </summary>
        public string CardVoucherTypeShort { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long CouponPutId { get; set; }

        /// <summary>
        /// 三级渠道ID列表
        /// </summary>
        public List<string> BusinessIDList { get; set; }
    }
}
