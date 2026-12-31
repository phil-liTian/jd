using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.AppStore.Enum
{
    public enum AppStoreOperatorField
    {
        #region 插件基础信息
        [Description("插件URL")]
        Url,
        [Description("插件状态")]
        PlugInStatus, 
        #endregion

        #region 商场插件信息
        [Description("商场插件状态")]
        MallPlugInStatus,
        [Description("备注")]
        Remark,
        [Description("服务金额")]
        ServicePrice,
        [Description("服务金额备注")]
        ServicePriceRemark,
        [Description("插件订单状态")]
        OrderStatus,
        [Description("插件订单状态备注")]
        OrderStatusRemark,
        [Description("计算状态状态")]
        SettlementStatus,

        [Description("合同编号")]
        ContractNo,
        [Description("合同编号备注")]
        ContractNoRemark,

        #endregion
    }
}
