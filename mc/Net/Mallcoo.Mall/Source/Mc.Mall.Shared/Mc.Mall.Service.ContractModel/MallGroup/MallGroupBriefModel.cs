using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.MallGroup
{
    /// <summary>
    /// 集团简略信息 用于列表查询
    /// </summary>
    public class MallGroupBriefModel
    {
        /// <summary>
        ///集团ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 项目类型 1|单项目  2|集团项目
        /// </summary>
        public int ProjectType { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Enum.Status Status { get; set; }

    }
}
