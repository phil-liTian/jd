using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ServiceModel
{

    public class MerchantSynchModel
    {
        /// <summary>
        /// Mallid
        /// </summary>
        public long mallid { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime Begin { get; set; }
        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        public DateTime End { get; set; }
        /// <summary>
        /// 项目编号
        /// </summary>
        public string Pno { get; set; }
        /// <summary>
        /// 街区配置
        /// </summary>
        public Dictionary<string, int> BlockConfig { get; set; }
        /// <summary>
        /// 1：通过3rd获取业态
        /// 2：通过映射关系表获取业态
        /// </summary>
        public int? FormatType { get; set; }
    }
}
