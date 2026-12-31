using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Invite
{
    public class InvitingActivityResponse : ResponseModel<InvitingActivityModel>
    {
    }

    public class InvitingActivityModel {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        public string InviteDetail { get; set; }

        /// <summary>
        /// 奖励规则
        /// </summary>
        public string RewardRule { get; set; }

        /// <summary>
        /// 奖励说明
        /// </summary>
        public string RewardNote { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        public ShareContentModel ShareContent { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 微信分享内容
        /// </summary>
        public ShareContentModel UserShareContent { get; set; }

        #region 标准邀请新增字段
        /// <summary>
        /// 邀请活动 头图
        /// </summary>
        public string Photo { get; set; }
        #endregion
    }

    public class ShareContentModel {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 海报
        /// </summary>
        public string Poster { get; set; }
    }
}
