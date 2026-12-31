using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class CT_Order_Cancel_Body
    {
        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 直接父单号，没拆单值为0；如，订单A拆成B和C，订单B再拆成D和E， 订单E的订单创建消息为：dParentOrderId的值为B，rootOrderId的值为A；
        /// </summary>
        public long dParentOrderId { get; set; }

        /// <summary>
        /// 顶级父单号，没拆单值为0 [TODO: 这种情况很少见，本次暂不处理]
        /// </summary>
        public long rootOrderId { get; set; }
        /// <summary>
        /// 渠道订单号
        /// </summary>
        public string channelOrderId { get; set; }

        /// <summary>
        /// 取消状态 
        /// 1、取消成功:
        /// 2、取消失败: 用户主动从页面发起取消时才有此动作,本次不接入
        /// 3、申请取消: 用户主动从页面发起取消时才有此动作,本次不接入
        /// 4、申请拒收: 用户申请拒收
        /// </summary>
        public int cancelStatus { get; set; }

    }
}
