using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    public class MQPerfectUserInfoRequest : MQBaseRequest<MQPerfectUserInfoModel>, ISearchKey
    {
        public override string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UserID}";
        }
    }

    public class MQPerfectUserInfoModel : IMQMessageModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 是否完善了必填字段
        /// </summary>
        public bool IsPerfectMustField { get; set; }
        /// <summary>
        /// 是否完善了所有字段
        /// </summary>
        public bool IsPerfectAllField { get; set; }
        /// <summary>
        /// 是否来自开卡
        /// </summary>
        public bool IsFromOpenCard { get; set; }
        public long GetMallID()
        {
            return MallID;
        }
        public long GetUID()
        {
            return UserID;
        }
    }
}
