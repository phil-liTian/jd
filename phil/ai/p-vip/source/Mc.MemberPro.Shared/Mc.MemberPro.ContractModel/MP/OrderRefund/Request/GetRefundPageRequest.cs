using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 退单列表分页查询 接口入参
    /// </summary>
    public class GetRefundPageRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 关键字：用户姓名、身份证号
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditState AuditState { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public RefundState RefundState { get; set; }

        /// <summary>
        /// 退单时间-开始
        /// </summary>
        public DateTime? RefundTimeStart { get; set; }

        /// <summary>
        /// 退单时间-结束
        /// </summary>
        public DateTime? RefundTimeEnd { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }
    }
}
