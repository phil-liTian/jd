using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 积分变更 入参
    /// </summary>
    public class ModifyMemberBonusRequest : BaseRequest
    {
        /// <summary>
        /// 应用一级渠道
        /// </summary>
        public string Channel1 { get; set; }

        /// <summary>
        /// 应用二级渠道
        /// </summary>
        public string Channel2 { get; set; }

        /// <summary>
        /// 应用三级渠道
        /// </summary>
        public string Channel3 { get; set; }

        /// <summary>
        /// 拓展渠道
        /// </summary>
        public string Expand { get; set; }

        /// <summary>
        /// 积分池ID
        /// </summary>
        public long BonusPoolId { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 关联唯一单号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 积分动作
        /// </summary>
        public int BonusAction { get; set; }

        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 第三方积分接口操作密码
        /// </summary>
        public string Pwd { get; set; }

        /// <summary>
        /// 积分操作时间
        /// </summary>
        public DateTime? BonusTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 是否只计算
        /// </summary>
        public bool isOnlyCheck { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public string BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 积分过期时间
        /// </summary>
        public DateTime? BonusClearTime { get; set; }

        public ModifyMemberBonusRequest()
        {
        }
    }

    /// <summary>
    /// 积分变更 出参
    /// </summary>
    public class ModifyMemberBonusResponse
    {
        /// <summary>
        /// 历史总积分(异步加积分该值无效) 
        /// </summary>
        public decimal totalBonus { get; set; }

        /// <summary>
        /// 当前可用积分(异步加积分该值无效)
        /// </summary>
        public decimal bonus { get; set; }

        /// <summary>
        /// 本次获取积分
        /// </summary>
        public decimal getBonus { get; set; }

        /// <summary>
        /// 积分计算详情
        /// </summary>
        public string bonusCalculateDetail { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNO { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 是否超上限
        /// </summary>
        public bool isUpLimit { get; set; }

        /// <summary>
        /// 卡级Id
        /// </summary>
        public long cardTypeId { get; set; }

    }
}
