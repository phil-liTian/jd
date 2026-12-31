using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ViewModel.CM
{
    /// <summary>
    /// 批量导入数据
    /// </summary>
    public class CustomerRequestModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long? UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 客户经理账号ID
        /// </summary>
        public long? CmsUserID { get; set; }


    }
}
