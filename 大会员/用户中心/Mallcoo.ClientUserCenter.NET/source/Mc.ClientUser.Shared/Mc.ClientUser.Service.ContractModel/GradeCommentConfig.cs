using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetGradeCommentConfigResponse : ResponseModel<GetGradeCommentConfigModel>
    {

    }

    public class GetGradeCommentConfigModel
    {
        public List<GradeCommentConfigModel> GradeCommentList { get; set; }
        /// <summary>
        /// 是否开启升降级备注配置
        /// </summary>
        public bool IsOpenGradeComment { get; set; }
    }

    public class GetGradeCommentConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
    /// <summary>
    /// 获取升降级备注配置
    /// </summary>
    public class GradeCommentConfigModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 备注内容
        /// </summary>
        public string Comment { get; set; }
    }
}
