using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel
{
    /// <summary>
    /// 订单参数
    /// </summary>
    public class SelOrderParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long MGroupID { get; set; }

        /// <summary>
        /// 方法
        /// </summary>
        public string JsFunc { get; set; }

        /// <summary>
        /// 基础规则ID
        /// </summary>
        public long IBIRID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string UserCard { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string UserPhone { get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public OrderSendStateType? SendState { get; set; }

        /// <summary>
        /// 参与开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 参与结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; }

    }
}
