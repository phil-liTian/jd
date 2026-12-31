using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.ViewModels
{
    /// <summary>
    /// 营销活动编辑页面状态请求参数
    /// </summary>
   public class TuanGoodsStateSubmitModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long TuanID { get; set; }

        /// <summary>
        /// 营销规则提交状态1：已经有，2：新增，3：删除
        /// </summary>
        public int State { get; set; }
    }
}
