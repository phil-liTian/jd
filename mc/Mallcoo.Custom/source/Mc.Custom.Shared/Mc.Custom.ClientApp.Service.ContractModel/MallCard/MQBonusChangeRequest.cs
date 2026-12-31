using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    public class MQBonusChangeRequest : RequestModel, ISearchKey
    {
        public string MallType { get; set; }
        public MQBonusChangeModel Data { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UserID}";
        }
    }

    public class MQBonusChangeModel
    {
        /// <summary>
        /// 事件ID
        /// </summary>
        public string EventID { get; set; }
        /// <summary> 
        /// 商场ID 
        /// </summary> 
        public long MallID { get; set; }
        /// <summary> 
        /// 用户ID 
        /// </summary> 
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary> 
        /// 变更积分
        /// </summary> 
        public double GetBonus { get; set; }

        /// <summary> 
        /// 变更后积分 
        /// </summary> 
        public double AfterBonus { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public int BonusAction { get; set; }
        /// <summary>
        /// 业务单号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 积分变更备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 积分变动时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
