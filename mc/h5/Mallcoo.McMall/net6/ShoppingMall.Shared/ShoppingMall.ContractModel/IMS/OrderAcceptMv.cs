using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.IMS
{
    /// <summary>
    /// 订单受理 IMS 消息推送
    /// </summary>
    public class OrderAcceptMv
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }


        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviterID { get; set; }

        /// <summary>
        /// 邀请人 类型  1-普通注册用户 | 2-分销员用户 | 3-经销商用户 | 4-厂商用户 | 5-平台用户
        /// </summary>
        public int InviterType { get; set; }

        /// <summary>
        /// 受理时间
        /// </summary>
        public DateTime AcceptTime { get; set; }

        /// <summary>
        /// 实付金额
        /// </summary>
        public double OrderAmount { get; set; }

        /// <summary>
        /// 是否是首单
        /// </summary>
        public int FirstOrder { get; set; }

    }

}
