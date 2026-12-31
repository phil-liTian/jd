using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 获取导入用户
    /// </summary>
    public class GetExportUserModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 用户iD
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public DrpUserType UserType { get; set; }

        /// <summary>
        /// 导入时间
        /// </summary>
        public DateTime ImportTime { get; set; }

        /// <summary>
        /// 角色注册时间
        /// </summary>
        public DateTime BecomeTime { get; set; }
    }
}
