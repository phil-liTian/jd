using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 检测图片的请求体
    /// </summary>
    public class ALiGreenImageScanRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 图片Url
        /// </summary>
        public string  ImageUrl { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 检测文字的请求体
    /// </summary>
    public class ALiGreenTextScanRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 文本
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }
}
