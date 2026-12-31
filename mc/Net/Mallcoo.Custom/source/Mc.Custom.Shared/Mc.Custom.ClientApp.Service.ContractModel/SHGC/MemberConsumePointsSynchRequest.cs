using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.SHGC
{
    /// <summary>
    /// 消费积分请求
    /// </summary>
    public class MemberConsumePointsSynchRequest
    {

        /// <summary>
        /// 项目号，香溢精彩天地1013【必填】
        /// </summary>
        public string pid { get; set; }
        /// <summary>
        /// 发生时间，yyyy-MM-dd HH:mm:ss【必填】
        /// </summary>
        public string occur_time { get; set; }
        /// <summary>
        /// 店铺号【必填】
        /// </summary>
        public string shop_code { get; set; }
        /// <summary>
        /// 会员UID【必填】
        /// </summary>
        public string vip_uid { get; set; }
        /// <summary>
        /// 会员名称【必填】
        /// </summary>
        public string vip_name { get; set; }
        /// <summary>
        /// 会员手机号【必填】
        /// </summary>
        public string vip_phone { get; set; }
        /// <summary>
        /// 事务 (0导入/1销售/2退货）【必填】
        /// </summary>
        public string trans_type { get; set; }
        /// <summary>
        /// 消费流水号【必填】
        /// </summary>
        public string billno { get; set; }
        /// <summary>
        /// 订单金额，原价，单位元【必填】
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 折扣金额，单位元【必填】
        /// </summary>
        public string discount { get; set; }
        /// <summary>
        /// 成交金额,成交金额 = 订单金额 - 折扣金额，单位元【必填】
        /// </summary>
        public string reality_amount { get; set; }
        /// <summary>
        /// 实收金额,所有付款方式金额之和，单位元【必填】
        /// </summary>
        public string pay_amount { get; set; }
        /// <summary>
        /// 参与积分金额,减掉不参与积分的付款方式的金额之和，单位元【必填】
        /// </summary>
        public string points_amount { get; set; }
        /// <summary>
        /// 本次获得积分,保存本获取到的积分
        /// </summary>
        public string member_points { get; set; }
        /// <summary>
        /// 冲减积分,记录退款时已冲减的积分数
        /// </summary>
        public string refund_member_points { get; set; }
        /// <summary>
        /// 收银员
        /// </summary>
        public string pos_cashier { get; set; }
        /// <summary>
        /// 销售订单号
        /// </summary>
        public string pos_billno { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string grade_code { get; set; }
        /// <summary>
        /// 会员销售记录表的唯一标识id
        /// </summary>
        public long? outside_id { get; set; }
    }
}
