using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券冻结/解冻 入参
    /// </summary>
    public class FreezeAndThawParam : BaseParam
    {
        /// <summary>
        /// 用户ID【三选一】
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 猫酷会员卡号【三选一】
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 用户手机号码【三选一】
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 事务ID【必填】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 是否冻结【必填】（true：冻结 false：解冻[恢复正常]）
        /// </summary>
        public bool IsFreeze { get; set; }

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，有一张不能冻结，则全部不会冻结）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }
    }
}
