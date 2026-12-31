using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 获取升降级备注配置 入参
    /// </summary>
    public class GetGradeCommentConfigRequest : BaseRequest
    {
        public long projectId { get; set; }
    }

    public class GetGradeCommentConfigResponse
    {
        public List<GetGradeCommentConfigDTO> gradeCommentConfigItemDTOS { get; set; }
        /// <summary>
        /// 是否开启升降级备注配置：0:否|1:是
        /// </summary>
        public int isOpenGradeComment { get; set; }
    }

    /// <summary>
    /// 获取升降级备注配置
    /// </summary>
    public class GetGradeCommentConfigDTO
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }
        /// <summary>
        /// 备注内容
        /// </summary>
        public string comment { get; set; }
    }

}
