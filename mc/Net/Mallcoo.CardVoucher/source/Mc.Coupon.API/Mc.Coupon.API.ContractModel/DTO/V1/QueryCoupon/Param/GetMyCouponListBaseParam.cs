using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参基础类
    /// </summary>
    public class GetMyCouponListBaseParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 查询类别【选填】
        /// 1：可用券（与券包"可用券"列表一致），
        /// 2：当前有效券（此时此刻该用户可以使用的券），
        /// 3：历史券（不可用的券，已过期、已使用、已作废、已删除等），
        /// 注：若此类别有值，则所有选填的查询条件，全部基于此类别下做查询
        /// </summary>
        public int SearchType { get; set; }

        /// <summary>
        /// 券类别集合【选填，不传默认查所有类别】
        /// </summary>
        public List<CardVoucherType> CouponTypeList { get; set; }

        /// <summary>
        /// 券过期开始时间【选填】
        /// </summary>
        public DateTime? OverdueTimeBegin { get; set; }

        /// <summary>
        /// 券过期结束时间【选填】
        /// </summary>
        public DateTime? OverdueTimeEnd { get; set; }

        /// <summary>
        /// 券使用状态【选填】
        /// </summary>
        public UseCouponState? UseState { get; set; }

        /// <summary>
        /// 投放ID集合【选填】
        /// </summary>
        public List<long> PICMIDList { get; set; }

        /// <summary>
        /// 一级渠道ID集合【选填】
        /// </summary>
        public List<string> ThirdPartyIDList { get; set; }

        /// <summary>
        /// 二级渠道ID集合【选填】
        /// </summary>
        public List<string> ThirdPartyItemIDList { get; set; }

        /// <summary>
        /// 三级渠道ID集合【选填】
        /// </summary>
        public List<string> BusinessIDList { get; set; }

        /// <summary>
        /// 业务来源【选填（当“SearchType = 2”时，才会使用此列，筛选能被当前业务来源核销的券）】
        /// </summary>
        public CouponChangeChannelV2? ChangeChannel { get; set; }
    }
}
