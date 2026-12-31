using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 渠道通用返回结果
    /// </summary>
    public class ChannelCommonRspResult
    {
        /// <summary>
        /// 渠道返回数据,json数据
        /// </summary>
        public string ChannelRspData { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public int Channel { get; set; }
    }
}