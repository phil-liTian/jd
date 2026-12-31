using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 用户会员卡级 DTO
    /// </summary>
    public class UserCardLevelBModel
    {
        /// <summary>
        /// 商场会员卡等级
        /// </summary>
        public string MallCardLevelID { get; set; }

        /// <summary>
        /// 付费会员卡等级
        /// </summary>
        public string VipCardLevelID { get; set; }
    }
}
