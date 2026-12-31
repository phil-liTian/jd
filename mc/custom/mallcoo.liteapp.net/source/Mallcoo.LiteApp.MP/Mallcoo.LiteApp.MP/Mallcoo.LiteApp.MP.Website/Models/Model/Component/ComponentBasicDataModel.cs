using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    ///  获取通用码组件设置的基础数据模型
    /// </summary>
    public class ComponentBasicDataModel
    {
        /// <summary>
        /// 业务种类
        /// </summary>
        public List<ComponentBasicDataBusinessEntity> Business { get; set; }

        /// <summary>
        /// ID,设置ID的时候请传入这个
        /// </summary>
        public long? SelectedMiniId { get; set; }

        /// <summary>
        /// 选择的环境地址
        /// </summary>
        public int? SelectedEnvironment { get; set; }
    }

    /// <summary>
    /// 业务描述
    /// </summary>
    public class ComponentBasicDataBusinessEntity
    {
        /// <summary>
        /// 业务Key值
        /// </summary>
        public int BusinessKey { get; set; }

        /// <summary>
        /// 业务名称
        /// </summary>
        public string BusinessValue { get; set; }
    }
}