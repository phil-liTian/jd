using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 渠道进件信息返回参数
    /// </summary>
    public class ChannelApplyMentInfoResponse : ResponseModel<ChannelApplyMentInfoModel>
    {


    }
    /// <summary>
    /// 渠道进件信息返回模板
    /// </summary>
    public class ChannelApplyMentInfoModel
    {
        /// <summary>
        /// 进件信息
        /// </summary>
        public string ApplyMentInfo { get; set; }

        /// <summary>
        /// 进件渠道,已经废弃
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
    }
}