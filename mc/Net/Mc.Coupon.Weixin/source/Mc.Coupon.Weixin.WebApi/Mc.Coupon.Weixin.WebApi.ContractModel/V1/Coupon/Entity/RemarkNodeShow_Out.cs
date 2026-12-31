using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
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