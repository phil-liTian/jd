using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.TrdData
{
    /// <summary>
    /// 大悦城大屏临时数据 - 数据类型
    /// </summary>
    public enum DYCBigScreenTempDataTypeEnum
    {
        /// <summary>
        /// 车流
        /// </summary>
        CarStream = 1,
        /// <summary>
        /// 客流-店铺
        /// </summary>
        TripShop = 2,
        /// <summary>
        /// 新增会员
        /// </summary>
        NewMember = 3,
        /// <summary>
        /// 店铺销售金额
        /// </summary>
        ShopSales = 4,
        /// <summary>
        /// 业态销售金额
        /// </summary>
        ComTypeSales = 5,
        /// <summary>
        /// 商场总销售
        /// </summary>
        SalesTotal = 6,
        /// <summary>
        /// 会员总消费金额
        /// </summary>
        CRMSalesTotal = 7,
        /// <summary>
        /// 单个会员消费金额
        /// </summary>
        MemberSales = 8,
        /// <summary>
        /// 楼层销售金额
        /// </summary>
        FloorSales = 10,
        /// <summary>
        /// 店铺非当日销售金额
        /// </summary>
        ShopSalesNotToday = 11,
    }
}
