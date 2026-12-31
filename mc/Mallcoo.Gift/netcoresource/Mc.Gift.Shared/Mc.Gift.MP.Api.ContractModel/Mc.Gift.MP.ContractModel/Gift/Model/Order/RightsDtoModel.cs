using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Order
{
    public class RightsDtoModel
    {
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }
        /// <summary>
        /// 优惠项编号 非必填 该规则下具体优惠项唯一id，核销时使用
        /// </summary>
        public string RightsID { get; set; }
        /// <summary>
        ///   优惠项名称 必填 优惠项名称如（300积分抵扣xx元）； 缴费、快照页、详情页 优惠名称（如：商场补贴）；
        /// </summary>
        public string RightsName { get; set; }
        /// <summary>
        ///     优惠金额 必填 金额时长至少二选一 金额单位分
        /// </summary>
        public int Amount { get; set; }
    }
}
