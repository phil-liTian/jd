using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class UserMergeWXCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 注册成功返回的积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 合并的用户是否有会员卡
        /// </summary>
        public bool MergeUserHasMallCard { get; set; }
    }

    //public class UserMergeWXRequest : RequestModel
    //{
    //    public long MallID { get; set; }
    //    public string Mobile { get; set; }
    //    public string OauthID { get; set; }
    //}

    public class UserMergeWXResponse : ResponseModel<UserMergeWXCModel>
    {

    }
}
