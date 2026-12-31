using Mc.DataAccess.Model.MallTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model
{
    /// <summary>
    /// 项目标签
    /// </summary>
    public class MallTagModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectId { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public String ProjectName { get; set; }

        /// <summary>
        /// 项目类型 0单项目 1集团
        /// </summary>
        public int ProjectType { get; set; }

        /// <summary>
        /// 预设标签
        /// </summary>
        public List<Tag> DefaultTags { get; set; }

        /// <summary>
        /// 自定义标签
        /// </summary>
        public List<Tag> CustomTags { get; set; }

        /// <summary>
        /// 第三方标签
        /// </summary>
        public List<Tag> ThirdPartyTags { get; set; }


    }

}
