using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 微信会员卡业务配置实体
    /// </summary>
    public class WxMemberBusConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        #region 待补录积分提醒配置
        /// <summary>
        /// 是否开启待补录积分提醒
        /// </summary>
        public bool IsWaitRecordBonusRemind { get; set; }
        /// <summary>
        /// 提示页面配置
        /// </summary>
        public List<int> BonusRemindPageList { get; set; }
        /// <summary>
        /// 弹窗图片
        /// </summary>
        public string BonusRemindPopupPhoto { get; set; }
        #endregion
        #region 自动入场功能配置
        /// <summary>
        /// 是否开启自动入场
        /// </summary>
        public bool IsAdmission { get; set; }
        #endregion
    }

    #region GetWxMemberBusConfig

    public class GetWxMemberBusConfigRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetWxMemberBusConfigResponse : ResponseModel<WxMemberBusConfigModel>
    {

    }
    #endregion
}
