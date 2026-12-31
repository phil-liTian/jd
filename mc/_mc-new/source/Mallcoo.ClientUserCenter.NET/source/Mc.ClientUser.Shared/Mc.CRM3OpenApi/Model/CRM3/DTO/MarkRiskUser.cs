using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 标记风险用户进入待审核列表 入参
    /// </summary>
    public class MarkRiskUserRequest : BaseRequest
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public string projectName { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他
        /// </summary>
        public int riskType { get; set; }

        /// <summary>
        /// 标记时间
        /// </summary>
        public DateTime riskTime { get; set; }

        /// <summary>
        /// 标记原因
        /// </summary>
        public string riskReason { get; set; }

        /// <summary>
        /// 异常消费信息列表
        /// </summary>
        public List<RiskConsumeRequest> riskConsumeList { get; set; }

        public MarkRiskUserRequest()
        {
            this.riskConsumeList = new List<RiskConsumeRequest>();
        }
    }

    /// <summary>
    /// 异常消费信息列表
    /// </summary>
    public class RiskConsumeRequest
    {
        /// <summary>
        /// 项目id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 商户id
        /// </summary>
        public long shopId { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string shopName { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime? tradeTime { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public decimal amount { get; set; }

        /// <summary>
        /// 获得积分
        /// </summary>
        public decimal bonus { get; set; }

        /// <summary>
        /// 类型，1：消费，2：积分
        /// </summary>
        public int type { get; set; }
        /// <summary>
        /// 外部单号
        /// </summary>
        public string refId { get; set; }
    }
}
