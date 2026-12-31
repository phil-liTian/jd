using Mc.MemberPro.ContractModel.MP.API.Privilege;
using Mc.MemberPro.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp
{
    /// <summary>
    /// 会员权益详情
    /// </summary>
    public class PrivilegeDetailModel
    {
        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubName { get; set; }
        /// <summary>
        /// 权益图标
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 权益详情
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 付费会员状态
        /// </summary>
        public Code.Common.MemberPlusStatusC MemberPlusStatus { get; set; }

        #region 支持卡级
        /// <summary>
        /// 是否显示支持的卡级信息
        /// </summary>
        public bool IsShowCardLevelOnPrivilege { get; set; }
        /// <summary>
        /// 支持切换到的卡ID集合
        /// </summary>
        public string SupportCardList { get; set; }

        #endregion

        #region 进度条
        /// <summary>
        /// 是否显示权益领取进度条
        /// </summary>
        public bool ProgressBarVisible { get; set; }
        /// <summary>
        /// 进度条权益总次数
        /// </summary>
        public int ProgressBarCount { get; set; }
        /// <summary>
        /// 已经领取的权益个数
        /// </summary>
        public long ReceiveCount { get; set; }
        #endregion

        #region 底部按钮
        /// <summary>
        /// 底部按钮是否显示
        /// </summary>
        public bool BottomMenuVisible { get; set; }
        /// <summary>
        /// 底部按钮名称
        /// </summary>
        public string BottomMenuName { get; set; }
        /// <summary>
        /// 底部按钮跳转地址
        /// </summary>
        public string BottomMenuUrl { get; set; }
        #endregion

        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType PrivilegeType { get; set; }

        #region 自动化营销规则
        public List<AutoMarketingRuleModel> AutoMarketingRules { get; set; }
        #endregion


        /// <summary>
        /// 当前（或过期前）卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 生效时间，也是最近一次购买，激活，变更卡级的时间
        /// </summary>
        public DateTime EnableTime { get; set; }
    }

    public class PrivilegeDetailRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 会员权益详情ID
        /// </summary>
        public long PrivilegeID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0},UserID:{1}", MallID.ToString(), UserID.ToString());
        }
    }

    public class PrivilegeDetailResponse : ResponseModel<PrivilegeDetailModel> { }
}
