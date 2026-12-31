using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 删除单个券模板投放数据接口参数
    /// </summary>
    public class ExportMPPutInCouponParam : BaseParam
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MPPICRID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long? UserID { get; set; }

        /// <summary>
        /// 用户卡号
        /// </summary>
        public string UserCard { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserPhone { get; set; }

        /// <summary>
        /// 异常用户
        /// </summary>
        public bool? IsException { get; set; }

        /// <summary>
        /// 发券状态
        /// </summary>
        public bool? SendStatus { get; set; }
    }
}
