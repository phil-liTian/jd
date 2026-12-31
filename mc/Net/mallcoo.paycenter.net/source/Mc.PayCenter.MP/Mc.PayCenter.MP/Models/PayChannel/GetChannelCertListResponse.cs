using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    public class GetChannelCertListResponse
    {
        public List<GetChannelCertFieldModel> ChannelCertlist { get; set; }
    }


    public class GetChannelCertFieldModel
    {
        /// <summary>
        /// 渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 参数标记
        /// </summary>
        public string ParamsLabel { get; set; }
        /// <summary>
        /// 间隔符
        /// </summary>
        public string SpaceChar { get; set; }
        /// <summary>
        /// 公共字符
        /// </summary>
        public string CommonCharacter { get; set; }
    }
}