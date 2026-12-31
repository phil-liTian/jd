using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 获取升级到目标卡条件 入参
    /// </summary>
    public class GetCardUpConditionRequest : BaseRequest
    {
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        public GetCardUpConditionRequest()
        {
        }
    }

    /// <summary>
    /// 获取升级到目标卡条件 出参
    /// </summary>
    public class GetCardUpConditionResponse
    {
        /// <summary>
        /// 目标会员卡名称
        /// </summary>
        public string memberCardName { get; set; }

        /// <summary>
        /// 目标会员卡ID
        /// </summary>
        public long memberCardId { get; set; }

        /// <summary>
        /// 当前会员卡ID
        /// </summary>
        public long currentMemberCardId { get; set; }

        /// <summary>
        /// 当前会员卡名称
        /// </summary>
        public string currentMemberCardName { get; set; }

        /// <summary>
        /// 升级会员卡条件集合
        /// </summary>
        public List<GradeConditionDTO> gradeConditionList;

        /// <summary>
        /// 条件类型，1代表“或”，2代表“且”
        /// </summary>
        public int ConditionType { get; set; }

        public GetCardUpConditionResponse()
        {
            this.gradeConditionList = new List<GradeConditionDTO>();
        }
    }
}
