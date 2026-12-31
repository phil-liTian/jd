using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{
    /// <summary>
    /// 请求参数
    /// </summary>
    public class MemberInfoForFYHRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Uid
        /// </summary>
        public long UID { get; set; }
    }
    /// <summary>
    /// 返回值
    /// </summary>
    public class MemberInfoForFYHResponse : ResponseModel<MemberInfoForFYH>
    {


    }
    /// <summary>
    /// data
    /// </summary>
    public class MemberInfoForFYH
    {
        /// <summary>
        /// 卡ID
        /// </summary>
        public long? CardTypeID { get; set; }
        /// <summary>
        ///    会员卡等级
        /// </summary>
        public ClientUser.Enum.CardLevel CardLevel { get; set; }
        /// <summary>
        ///  当前会员卡名称（等级）
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 卡代码
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 0.可领取
        /// 1.已领取
        /// 2.可升级
        /// </summary>
        public int RewardType { get; set; }

        /// <summary>
        /// bfc卡标题
        /// </summary>
        public string bfcCardTitle { get; set; }
        /// <summary>
        /// fyh卡标题
        /// </summary>
        public string fyhCardTitle { get; set; }
        /// <summary>
        /// 复游会卡代码
        /// </summary>
        public string fyhCardCode { get; set; }

    }

    public class FYHRightsCardConfig
    {
        /// <summary>
        /// 复游会卡代码
        /// </summary>
        public string fyhCardCode { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public ClientUser.Enum.CardLevel bfcCardLevel { get; set; }
        /// <summary>
        /// bfc卡标题
        /// </summary>
        public string bfcCardTitle { get; set; }
        /// <summary>
        /// fyh卡标题
        /// </summary>
        public string fyhCardTitle { get; set; }
    }
}
