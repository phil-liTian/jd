using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ShopCMSUserModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 登录名
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        /// 昵称，显示名称
        /// </summary>
        public string NickName { get; set; }


        /// <summary>
        /// 手机号
        /// </summary>        
        public string Mobile { get; set; }
    }
}
