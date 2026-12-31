using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    /// <summary>
    /// 商场规则视图实体
    /// </summary>
    public class McRVMallRuleConfigViewModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable { get; set; }
        /// <summary>
        /// 是否初始化商户识别模版
        /// </summary>
        public bool IsInitOCRShopTemplate { get; set; }
        /// <summary>
        /// 商场授权类型-维保类型
        /// </summary>
        public string MaintTypeName { get; set; }
        /// <summary>
        /// 商场授权状态-维保状态（1:启用中；2:即将过期；3:已过期）
        /// </summary>
        public int MaintStatus { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
