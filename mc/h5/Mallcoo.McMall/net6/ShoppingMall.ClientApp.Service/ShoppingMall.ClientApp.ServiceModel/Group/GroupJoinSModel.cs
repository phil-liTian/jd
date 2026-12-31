using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团参与表Model
    /// </summary>
    public class GroupJoinSModel
    {
        #region 参与用户信息

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UName { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avator { get; set; }

        /// <summary>
        /// 参与类型
        /// </summary>
        public JoinType JoinType { get; set; }
        
        #endregion
    }
}
