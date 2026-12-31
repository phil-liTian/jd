using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    #region 备用字段
    /// <summary>
    /// 备用字段
    /// </summary>
    public class RemarkNodeShow_Out
    {
        /// <summary>
        /// 原始字段名
        /// </summary>
        public string OriginalName { get; set; }

        /// <summary>
        /// 原始字段值
        /// </summary>
        public string OriginalValue { get; set; }

        /// <summary>
        /// 描述字段名
        /// </summary>
        public string DescName { get; set; }

        /// <summary>
        /// 描述字段值
        /// </summary>
        public string DescValue { get; set; }

        /// <summary>
        /// 是否展示在页面上（true：展示，false：展示）
        /// </summary>
        public bool IsShowOnPage { get; set; }
    }
    #endregion
}
