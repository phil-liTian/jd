using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 用户信息实体-[多券领取接口]
    /// </summary>
    public class SendCoupon_UserInfo
    {       
        /// <summary>
        /// 事务ID【非必传】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【必填】【不可重复】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 投放ID【必填】
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名【选填】
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称【选填】
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员卡号【选填】
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码【选填】
        /// </summary>
        public string Mobile { get; set; }

        #region 场次券类型专用
        /// <summary>
        /// 券启用时间【场次券类型专用 且 必填】
        /// </summary>
        public DateTime? EnableTimeC { get; set; }

        /// <summary>
        /// 券过期时间【场次券类型专用 且 必填】
        /// </summary>
        public DateTime? OverdueTimeC { get; set; }

        /// <summary>
        /// 券场次信息描述【场次券类型专用】
        /// </summary>
        public string EntranceVoucherInfo { get; set; }

        /// <summary>
        /// 备用字段集合，多个按顺序传入【目前场次券类型专用，选填】
        /// </summary>
        public List<Remark_Node> RemarkNodeList { get; set; }
        #endregion
    }
}
