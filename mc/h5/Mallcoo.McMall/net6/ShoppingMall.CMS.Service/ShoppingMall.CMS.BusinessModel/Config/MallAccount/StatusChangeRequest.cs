using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config.MallAccount
{
    /// <summary>
    /// 状态变更
    /// </summary>
    public class StatusChangeRequest
    {
        /// <summary>
        /// 商场iD
        /// </summary>
        public long MallID { get;set; }

        /// <summary>
        /// 记录id
        /// </summary>
        public long ID { get;set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get;set; }
    }
}
