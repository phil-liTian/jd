using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Model
{
    /// <summary>
    /// 轮播图
    /// </summary>
    public class PluginTypeModel
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 父
        /// </summary>
        public string ParentID { get; set; }
    }
}
