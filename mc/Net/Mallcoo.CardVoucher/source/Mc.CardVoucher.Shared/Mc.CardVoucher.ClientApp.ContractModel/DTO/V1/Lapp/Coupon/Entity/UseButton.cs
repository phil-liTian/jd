using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 券 使用按钮配置
    /// </summary>
    public class UseButton
    {
        /// <summary>
        /// 券使用按钮动作类型
        /// </summary>
        public int UseButtonType { get; set; }

        /// <summary>
        /// 券使用按钮url地址
        /// </summary>
        public string UseButtonUrl { get; set; }

        /// <summary>
        /// 券使用按钮名字
        /// </summary>
        public string UseButtonName { get; set; }
    }
}
