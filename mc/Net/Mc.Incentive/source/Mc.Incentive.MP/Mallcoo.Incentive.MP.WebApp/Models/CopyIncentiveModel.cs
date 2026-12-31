using Mc.ClientUser.Service.ContractModel;
using Mc.Incentive.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Incentive.MP.WebSite
{
    /// <summary>
    /// 点击复制显示页面数据
    /// </summary>
    public class CopyIncentiveModel
    {
        /// <summary>
        /// 会员
        /// </summary>
        public List<MemberCardConfigModel> MemberCardList { get; set; }

        /// <summary>
        /// 基础规则信息
        /// </summary>
        public IncentiveBaseRule BaseRule { get; set; }

        /// <summary>
        /// 已选择的商家数据
        /// </summary>
        public object ChoiceJoinShopList { get; set; }

        /// <summary>
        /// 已选择的业态数据
        /// </summary>
        public object ChoiceJoinYeTaiList { get; set; }


        /// <summary>
        /// 已选择的街区数据
        /// </summary>
        public object ChoiceJoinSheetList { get; set; }

        /// <summary>
        /// 商家与业态数据集合
        /// </summary>
        public object JoinJsonList { get; set; }

        /// <summary>
        /// 已选商家数据集合
        /// </summary>
        public object ChoiceJoinMallList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CopyIncentiveModel()
        {
            MemberCardList = new List<MemberCardConfigModel>();
            BaseRule = new IncentiveBaseRule();
        }

    }
}