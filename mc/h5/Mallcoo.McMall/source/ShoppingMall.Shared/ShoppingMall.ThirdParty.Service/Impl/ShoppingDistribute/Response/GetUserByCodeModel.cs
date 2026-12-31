using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 根据UserCode 获取用户信息
    /// </summary>
    public class GetUserByCodeModel
    {

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 邀请人ID （用户ID）
        /// </summary>
        public long InviteId { get; set; }

        /// <summary>
        /// 手机号国际区号
        /// </summary>
        public string CountryCode { get; set; }
    }
}
