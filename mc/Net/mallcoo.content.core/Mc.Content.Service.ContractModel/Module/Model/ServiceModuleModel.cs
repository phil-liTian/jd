using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Module.Model
{
    /// <summary>
    /// 服务模块列表返回Model
    /// </summary>
    public class ServiceModuleModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 图标（对应 TitleImage）
        /// </summary>
        public string Icon { get; set; }
    }
}