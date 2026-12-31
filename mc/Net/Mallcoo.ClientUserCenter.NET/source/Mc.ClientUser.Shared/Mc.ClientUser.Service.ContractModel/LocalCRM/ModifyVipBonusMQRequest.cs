using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel.LocalCRM
{
    /// <summary>
    /// 积分变更事件
    /// </summary>
    public class ModifyVipBonusMQRequest : RequestModel, ISearchKey
    {
        /// <summary> 
        /// 商场ID 
        /// </summary> 
        public long MallID { get; set; }
        /// <summary> 
        ///crm用户ID 
        /// </summary> 
        public string CardRefID { get; set; }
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
        public BonusAction BonusAction { get; set; }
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
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public string CardTypeID { get; set; } 

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
}
