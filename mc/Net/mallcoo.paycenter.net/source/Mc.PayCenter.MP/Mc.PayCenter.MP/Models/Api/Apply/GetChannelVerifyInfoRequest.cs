using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 获取渠道验证信息请求参数
    /// </summary>
    public class GetChannelVerifyInfoRequest
    {
        /// <summary>
        /// 进件渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }

        
    }
}