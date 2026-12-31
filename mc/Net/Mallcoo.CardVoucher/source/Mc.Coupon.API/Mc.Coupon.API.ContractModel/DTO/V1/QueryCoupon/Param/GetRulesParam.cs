using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取可用券模板入参[参数]
    /// </summary>
    public class GetRulesParam : BaseParam
    {
        /// <summary>
        /// 集团ID【集团业务必填，否则请勿传入】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID【商场和商家业务必填，集团业务请勿传入】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID【商家业务必填，集团业务请勿传入】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券模板名称（标题）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券模板编号(各券模块自己的编号)
        /// </summary>
        public string PlatformRuleNo { get; set; }

        /// <summary>
        /// 每页数量，默认为10
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 分页 页码，默认为1
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 卡券类型【猫酷券专用，传入枚举值，逗号隔开，例"1,4,5",可空""
        /// Vouchers|1，DiscountCoupon|2，ExchangeVoucher|3，Coupon|4，ParkingTicket|5，BuyCoupons|6，EntranceVoucher|6】
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 核销方【猫酷券专用，传入枚举值，只能传一个。默认为0，表示不限制】
        /// 1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 券模板状态
        /// </summary>
        public int CardVoucherRuleStatus { get; set; }

        /// <summary>
        /// 是否仅获取有效可用的数据
        /// </summary>
        public bool isOnlyValidData { get; set; }

        /// <summary>
        /// 集团券模板编号
        /// </summary>
        public string GroupRuleNo { get; set; }

        /// <summary>
        /// 所属方类别（查询用）
        /// </summary>
        public BlevelType BlevelType { get; set; }

        /// <summary>
        /// 支持的适用业务集合
        /// </summary>
        public List<int> ApplyChannelList { get; set; }

        /// <summary>
        /// 创建时间-开始时间
        /// </summary>
        public DateTime CreateTimeStart { get; set; }

        /// <summary>
        /// 创建时间-结束时间
        /// </summary>
        public DateTime CreateTimeEnd { get; set; }

        /// <summary>
        /// 修改时间-开始时间
        /// </summary>
        public DateTime UpdateTimeStart { get; set; }

        /// <summary>
        /// 修改时间-结束时间
        /// </summary>
        public DateTime UpdateTimeEnd { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetRulesParam()
        {
            pageSize = 10;
            pageIndex = 1;
            Verification = 0;
            isOnlyValidData = false;
            BlevelType = BlevelType.Mall_GroupToMall_ShopToMall;
        }

    }
}
