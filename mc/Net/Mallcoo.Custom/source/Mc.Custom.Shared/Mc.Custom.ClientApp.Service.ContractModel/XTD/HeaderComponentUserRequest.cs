using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 获取新天地头组件的用户信息请求
    /// </summary>
    public class HeaderComponentUserRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }
        //
        // 摘要:
        //     是否获取实时积分
        public bool ISRealBonus { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}"; ;
        }
    }
    /// <summary>
    /// 新天地头组件的用户信息model
    /// </summary>
    public class HeaderComponentUserModel
    {
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 当前会员卡名称（等级）
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 积分(当前拥有的)   
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 券数量
        /// </summary>
        public long CouponCount { get; set; }
        /// <summary>
        /// 未读通知数量
        /// </summary>
        public long UnReadNoticeCount { get; set; }
    }
}
