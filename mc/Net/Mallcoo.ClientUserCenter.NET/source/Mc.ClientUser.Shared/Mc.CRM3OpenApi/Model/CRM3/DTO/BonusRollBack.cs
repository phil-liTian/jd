using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 积分回滚 入参
    /// </summary>
    public class BonusRollBackRequest : BaseRequest
    {
        /// <summary>
        /// 应用一级渠道
        /// </summary>
        public string channel1 { get; set; }

        /// <summary>
        /// 应用二级渠道
        /// </summary>
        public string channel2 { get; set; }

        /// <summary>
        /// 应用三级渠道
        /// </summary>

        public string channel3 { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>

        public long projectID { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal bonus { get; set; }

        /// <summary>
        /// 关联唯一单号
        /// </summary>
        public string refID { get; set; }

        /// <summary>
        /// 积分动作
        /// </summary>
        public int bonusAction { get; set; }

        /// <summary>
        /// 积分原因
        /// </summary>
        public string reason { get; set; }

        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string other { get; set; }

        /// <summary>
        /// 积分回滚单号
        /// </summary>
        public string rollBackRefID { get; set; }

        /// <summary>
        /// 业务来源ID
        /// </summary>
        public string businessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string businessSourceData { get; set; }

        public BonusRollBackRequest()
        {
        }
    }

    /// <summary>
    /// 积分回滚 出参
    /// </summary>
    public class BonusRollBackResponse
    {
        /// <summary>
        /// 当前可用积分(异步加积分该值无效)
        /// </summary>
        public decimal bonus { get; set; }

        /// <summary>
        /// 变更积分
        /// </summary>
        public decimal getBonus { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNO { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 卡级Id
        /// </summary>
        public long cardTypeId { get; set; }
    }
}
