using Mc.MemberPro.Code.Common;
using Mc.MemberPro.ContractModel.ClientApp.Order;
using Mc.MemberPro.ContractModel.ClientApp.Public;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp
{
    /// <summary>
    /// 超级会员主页Model
    /// </summary>
    public class MemberPlusFoolterModel
    {
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
       
        /// <summary>
        /// 付费会员状态
        /// </summary>
        public MemberPlusStatusC MemberPlusStatus { get; set; }

        /// <summary>
        /// 卡级ID
        /// </summary>
        public long CardLevelID { get; set; }

        /// <summary>
        /// 底栏显示的金额
        /// </summary>
        public double ShowPrice { get; set; }

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        #region 相对有效期【IndateType.RelativeCycle】
        /// <summary>
        /// 有效期（周期）
        /// </summary>
        public ValidDate ValidDate { get; set; }
        #endregion

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime FixedDateEnd { get; set; }
        #endregion

        /// <summary>
        /// 是否显示兑换码总开关
        /// </summary>
        public bool IsShowRedeem { get; set; }

        /// <summary>
        /// 分享入口开关
        /// </summary>
        public bool IsShare { get; set; }
    }
}
