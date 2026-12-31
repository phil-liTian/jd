using Mc.Tuan.API.ContractModel.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    /// <summary>
    /// 团购确认详情页响应
    /// </summary>
    public class TuanConfirmDetailResponse : ResponseModel<TuanConfirmDetailModel>
    {
    
    }

    public class TuanConfirmDetailModel
    {
        /// <summary>
        /// 服务器时间
        /// </summary>
        public long ServerTime { get; set; }
        /// <summary>
        /// 团购
        /// </summary>
        public TuanDetailDto Tuan { get; set; }
        /// <summary>
        /// 商品集合
        /// </summary>
        public List<TuanGoodsDto> TuanGoods { get; set; }
        /// <summary>
        /// 团购是否有限购
        /// </summary>
        public bool IsLimit { get; set; }
        /// <summary>
        /// 限购数量
        /// </summary>
        public int BuyLimit { get; set; }
        /// <summary>
        /// 显示退款
        /// </summary>
        public bool DisplayRefund { get; set; }
        /// <summary>
        /// 使用新支付流程
        /// </summary>
        public bool NewPay { get; set; }
        /// <summary>
        /// 是否已预约提醒
        /// </summary>
        public bool Applied { get; set; }

        /// <summary>
        /// 商场配置的付费会员名称
        /// </summary>
        public string PaidMembersName { get; set; }
        /// <summary>
        /// 总积分
        /// </summary>
        public long TotalScore { get; set; }

        /// <summary>
        /// 购买机会数量
        /// </summary>
        public int BuyChanceTotalLimit { get; set; }

        /// <summary>
        /// 是否营销活动购买机会限购
        /// </summary>
        public bool IsBuyChanceLimit { get; set; }

        /// <summary>
        /// 可使用的购买机会
        /// </summary>
        public int CanUseBuyChance { get; set; }

        /// <summary>
        /// 额外机会说明
        /// </summary>
        public string ExtraChanceDesc { get; set; }

        /// <summary>
        /// 是否开启买家留言
        /// </summary>
        public bool IsOpenBuyerMsg { get; set; }
    }
}
