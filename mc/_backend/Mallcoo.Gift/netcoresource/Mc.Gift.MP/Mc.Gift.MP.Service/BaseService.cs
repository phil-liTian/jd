using System;
using System.Collections.Generic;

namespace Mc.Gift.MP.Service
{
    public class BaseService
    {
        /// <summary>
        /// 当前登录人信息
        /// </summary>
        public User? CurrentUser { get; set; }
        public class User
        {
            /// <summary>
            /// 当前登录用户名
            /// </summary>
            public string UserName { get; set; } = "";
            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get { return MallIDList != null && MallIDList.Count > 0 ? MallIDList[0] : 0; } }
            /// <summary>
            /// 当前登录用户id
            /// </summary>
            public long UserId { get; set; }
            /// <summary>
            /// 当前商场名称
            /// </summary>
            public string MallName { get; set; } = "";
            /// <summary>
            /// 昵称
            /// </summary>
            public string NickName { get; set; } = "";
            /// <summary>
            /// 真实姓名
            /// </summary>
            public string RealName { get; set; } = "";
            /// <summary>
            /// 手机号
            /// </summary>
            public string Mobile { get; set; } = "";
            /// <summary>
            /// 公司
            /// </summary>
            public string Company { get; set; } = "";
            /// <summary>
            /// 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
            /// </summary>
            public int IdentityType { get; set; }
            /// <summary>
            /// 电子邮箱
            /// </summary>
            public string Email { get; set; } = "";
            /// <summary>
            /// 用户认证来源 0：猫酷创建 1.第三方认证
            /// </summary>
            public int AuthType { get; set; }
            /// <summary>
            /// 所属商场
            /// </summary>
            public List<long> MallIDList { get; set; }
            /// <summary>
            /// 商户ID
            /// </summary>
            public long ShopID { get; set; }
            /// <summary>
            /// 商户名称
            /// </summary>
            public string ShopName { get; set; } = "";
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public bool CheckMallPermission(long? mallID)
        {
            var flag = false;

            if (mallID.HasValue)
            {
                flag = CurrentUser.IdentityType == 1
                    || CurrentUser.MallIDList.Contains(mallID.Value);
            }

            return flag;
        }
    }
}
