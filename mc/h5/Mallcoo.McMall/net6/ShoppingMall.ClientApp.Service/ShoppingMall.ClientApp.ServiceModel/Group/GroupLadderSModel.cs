using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团阶梯数据Model
    /// </summary>
    public class GroupLadderSModel
    {
        /// <summary>
        /// 拼团阶梯ID
        /// </summary>
        public long GLadderID { get; set; }

        /// <summary>
        /// 拟参团人数
        /// </summary>
        public long Size { get; set; }

        /// <summary>
        /// 当前成团数量
        /// </summary>
        public long GroupCount { get; set; }

        /// <summary>
        /// 当前拼单中的人数
        /// </summary>
        public long JoinCount { get; set; }
    }
}
