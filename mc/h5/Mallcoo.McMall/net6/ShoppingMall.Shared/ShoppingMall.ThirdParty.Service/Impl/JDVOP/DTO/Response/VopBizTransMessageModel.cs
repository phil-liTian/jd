using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// JDVOP消息外层Model
    /// </summary>
    public class VopBizTransMessageModel
    {
        /// <summary>
        /// 消息ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public string Updated { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string Created { get; set; }
        /// <summary>
        /// 是否有效消息
        /// </summary>
        public int Yn { get; set; }
        /// <summary>
        /// 消息类型
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 客户ID
        /// </summary>
        public string ClientId { get; set; }
        /// <summary>
        /// 消息正文
        /// </summary>
        public string Content { get; set; }
    }
}
