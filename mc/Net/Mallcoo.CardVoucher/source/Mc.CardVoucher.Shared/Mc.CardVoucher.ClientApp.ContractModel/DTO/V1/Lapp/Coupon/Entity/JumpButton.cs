using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 跳转按钮
    /// </summary>
    public class JumpButton
    {
        /// <summary>
        /// 显示按钮（true：显示，false：不显示）
        /// </summary>
        public bool Show { get; set; }

        /// <summary>
        /// 按钮名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 系统资源ID
        /// </summary>
        public long SysResID { get; set; }

        /// <summary>
        /// 跳转url
        /// </summary>
        public string Url { get; set; }
    }
}
