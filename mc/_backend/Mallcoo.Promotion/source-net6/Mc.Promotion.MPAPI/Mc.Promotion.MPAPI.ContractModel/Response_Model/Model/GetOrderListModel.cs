using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 活动订单列表Model
    /// </summary>
    public class GetOrderListModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 订单状态【1、待支付；2、已支付；3、退款审核；4、已退款；5、报名成功;6、已取消】
        /// </summary>
        public int OrderStatus { get; set; }
        /// <summary>
        /// 下单时间
        /// </summary>
        public string OrderTime { get; set; }
        /// <summary>
        /// 下单人昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 支付类型[0、免费；1、全积分；2、全金额；3、混合支付]
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 订单积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 实际支付金额
        /// </summary>
        public decimal ActualPayAmount { get; set; }

    }
}
