using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1
{
    public class CouponConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否启用微信券体系
        /// </summary>
        public bool IsWXCoupon { get; set; }

        /// <summary>
        /// 是否强制关注微信公众号(IsWXAttentionPublicNumber)
        /// </summary>
        public bool IsWXAPN { get; set; }

        /// <summary>
        /// 是否需要校验使用者手机
        /// </summary>
        public bool IsVerifyPhone { get; set; }

        /// <summary>
        /// 是否开启口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 商场核销口令
        /// </summary>
        public string Password { get; set; }

        #region 撤销核销

        /// <summary>
        /// 是否允许撤销核销
        /// </summary>
        public bool IsAllowCancelRecord { get; set; }

        /// <summary>
        /// 券核销之后多少小时之内能撤销核销（默认24小时）
        /// </summary>
        public int AllowRevokeHours { get; set; }

        /// <summary>
        /// 允许撤销核销次数（0代表无上限）
        /// </summary>
        public int AllowRevokeCount { get; set; }

        #endregion

        /// <summary>
        /// 券类型集合
        /// </summary>
        public List<int> TypeList { get; set; }

        /// <summary>
        /// 第三方卡券类型 1. 猫酷券系统  2：集团券系统
        /// </summary>
        public int CouponSysType { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CouponConfigModel()
        {
            TypeList = new List<int>();
        }
    }
}
