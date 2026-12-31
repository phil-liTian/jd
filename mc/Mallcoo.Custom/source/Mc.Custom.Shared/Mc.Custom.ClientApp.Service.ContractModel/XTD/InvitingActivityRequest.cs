using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class InvitingActivityRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long? InviteID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},inviteid:{InviteID}";
        }
    }



    /// <summary>
    /// 邀请成功
    /// </summary>
    public class InvitSuccessRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 外部关联编号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID},inviteid:{InvitedUID}";
        }
    }
}
