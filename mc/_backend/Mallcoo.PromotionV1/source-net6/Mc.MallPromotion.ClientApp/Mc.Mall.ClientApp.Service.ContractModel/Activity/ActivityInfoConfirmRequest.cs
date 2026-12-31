using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 信息确认也入参
    /// </summary>
    public class ActivityInfoConfirmRequest : BaseParam,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public string SessionID { get; set; }

        ///// <summary>
        ///// 选择的场次信息集合
        ///// </summary>
        //public List<ActivitySessionV2Model> SessionList { get; set; }

        /// <summary>
        /// 选择的场次信息集合
        /// </summary>
        public string ChoiseSessionList { get; set; } = "";
        /// <summary>
        /// 版本【0、之前；1、实名；】
        /// </summary>
        public int Version { get; set; } = 0;

        /// <summary>
        /// 会员等级卡类型ID
        /// </summary>
        public long MemberLevelCardTypeID { get; set; } = 0;

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class BaseParam : RequestModel { }
}
