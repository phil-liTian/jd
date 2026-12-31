using Mc.Incentive.Enum.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel.MP.ExtraChance
{
    /// <summary>
    /// 额外参与机会列表分页Model
    /// </summary>
    public class ExtraChancePageModel
    {
        /// <summary>
        /// 额外参与机会展示Model集合
        /// </summary>
        public List<ExtraChanceModel> ExtraChanceModelList { get; set; }

        /// <summary>
        /// 当前查询条件下的总数量
        /// </summary>
        public long Count { get; set; }
    }

    /// <summary>
    /// 额外参与机会展示Model
    /// </summary>
    public class ExtraChanceModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 用户相关信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion

        /// <summary>
        /// 满赠基础规则ID(IncentiveBaseRule._id)
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠高级规则ID(IncentiveAdvancedRule._id)
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 满赠基础规则名称(IncentiveBaseRule.Name)
        /// </summary>
        public string IBRName { get; set; }

        /// <summary>
        /// 满赠高级规则名称(IncentiveAdvancedRule.Name)
        /// </summary>
        public string IARName { get; set; }

        /// <summary>
        /// 参与次数
        /// </summary>
        public int JoinLimitCount { get; set; }

        /// <summary>
        /// 剩余参与次数
        /// </summary>
        public int StoreOverJoinLimitCount { get; set; }

        /// <summary>
        /// 发放渠道
        /// </summary>
        public ChannelType Channel { get; set; }

        #region 名额可用时间
        /// <summary>
        /// 名额可用时间【开始】
        /// </summary>
        public DateTime EnableBeginTime { get; set; }

        /// <summary>
        /// 名额可用时间【结束】
        /// </summary>
        public DateTime EnableEndTime { get; set; }
        #endregion

        #region 基本信息
        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        #endregion
    }
}
