using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 商户附件上传请求
    /// </summary>
    public class MallShopAttachUploadRequest
    {

        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string ImgUrl { get; set; }
        /// <summary>
        /// 附件类型
        /// </summary>
        public JdAAttachType AttachType { get; set; }

        /// <summary>
        /// 验证
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (string.IsNullOrEmpty(ImgUrl) || (ApplyChannel == ApplyChannelType.JdaWhiteBill && AttachType == JdAAttachType.None))
            {
                return false;
            }
            return true;
        }
    }
}