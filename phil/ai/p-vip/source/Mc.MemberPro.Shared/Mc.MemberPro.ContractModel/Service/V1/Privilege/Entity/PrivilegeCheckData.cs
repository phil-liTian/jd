using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.Privilege
{
    /// <summary>
    /// 上传发放权益记录接口 检查返回DTO
    /// </summary>
    public class PrivilegeCheckData
    {
        /// <summary>
        /// 权益ID
        /// </summary>
        public long MemberPlusPrivilegeID { get; set; }

        /// <summary>
        /// 权益名称
        /// </summary>
        public string MemberPlusPrivilegeName { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 付费会员ID
        /// </summary>
        public long MemberPlusID { get; set; }

        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 权益优惠价值
        /// </summary>
        public double Cost { get; set; }

        #region 用户会员基本信息
        /// <summary>
        /// 用户ID / 下单人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名 / 下单人姓名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        #endregion
    }
}
