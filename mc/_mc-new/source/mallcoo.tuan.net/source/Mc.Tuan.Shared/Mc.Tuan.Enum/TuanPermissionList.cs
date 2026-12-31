using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 团购权限点
    /// </summary>
    public enum TuanPermissionList
    {
        /// <summary>
        ///  团购分类列表
        /// </summary>
        category_List,
        /// <summary>
        ///  团购分类编辑
        /// </summary>
        category_Edit,
        /// <summary>
        ///  团购列表
        /// </summary>
        tuan_List,
        /// <summary>
        ///  团购列表导出
        /// </summary>
        tuan_List_Export,
        /// <summary>
        ///  团购编辑
        /// </summary>
        tuan_Edit,
        /// <summary>
        /// 全局配置编辑
        /// </summary>
        globalConfig_Edit,
        /// <summary>
        ///  团购订单列表
        /// </summary>
        order_List,
        /// <summary>
        ///  团购订单编辑
        /// </summary>
        order_Edit,
        /// <summary>
        ///  团购退款订单列表
        /// </summary>
        refundOrder_List,
        /// <summary>
        ///  团购退款订单编辑
        /// </summary>
        refundOrder_Edit,
        /// <summary>
        /// 团购配置
        /// </summary>
        tuanSetting,
        /// <summary>
        /// 拼团
        /// </summary>
        Group_Add,
        /// <summary>
        /// 营销活动
        /// </summary>
        activity_Edit,
        /// <summary>
        /// 企微配置
        /// </summary>
        enterprise_Edit,
        /// <summary>
        /// 团购支持分账
        /// </summary>
        EnableShareProfit,
        /// <summary>
        /// 刷数据
        /// </summary>
        RefreshGoods,
    }
}
