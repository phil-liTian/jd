using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 贴纸设置
    /// </summary>
    public class WatermarkModel 
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 选项图片
        /// </summary>
        public string OptionPhoto { get; set; }
        /// <summary>
        /// 水印
        /// </summary>
        public string Watermark { get; set; }
        /// <summary>
        /// 水印名称
        /// </summary>
        public string Title { get; set; }
    }
}
