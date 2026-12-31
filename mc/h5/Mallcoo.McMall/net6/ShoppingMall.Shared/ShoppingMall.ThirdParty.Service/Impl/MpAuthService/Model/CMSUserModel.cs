using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.MpAuthService.Model
{
    public class CMSUserModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>

        public long ID{get;set;}

        /// <summary>
        /// 登录名
        /// </summary>

        public string Name{get;set;}

        /// <summary>
        /// 昵称，显示名称
        /// </summary>

        public string NickName{get;set;}

        /// <summary>
        /// 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
        /// </summary>

        public int UserType{get;set;}
    }
}
