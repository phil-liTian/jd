using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Use
{
    /// <summary>
    /// 后台券核销返回Model
    /// </summary>
    public class VerificationModel
    {
        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券类型描述
        /// </summary>
        public string TypeDesc { get; set; }

        /// <summary>
        /// 券简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 核销的券信息集合
        /// </summary>
        public List<VerifiCouponModel> CouponList { get; set; }
    }

    /// <summary>
    /// 核销的券明细信息
    /// </summary>
    public class VerifiCouponModel
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 核销主体名
        /// </summary>
        public string OperatorBodyName { get; set; }

        /// <summary>
        /// 核销人名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 券使用状态描述
        /// </summary>
        public string UseStateDesc { get; set; }

        /// <summary>
        /// 券领取时间描述
        /// </summary>
        public string ReceiveTimeDesc { get; set; }

        /// <summary>
        /// 券操作时间描述
        /// </summary>
        public string OperatorTimeDesc { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
    }
}
