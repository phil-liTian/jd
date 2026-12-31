using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.Api.Params
{
    public class SaveChannelParamsRequest
    {
        public string Channel { get; set; }
        public int ChannelEnum { get; set; }
        public int ExcuteType { get; set; }
        public long Id { get; set; }
        /// <summary>
        /// 参数结构
        /// </summary>
        public List<SaveChannelParamsItem> AccountParamsItems { get; set; }

        public class SaveChannelParamsItem
        {
            public string ParamsName { get; set; }
            public string ParamsDesc { get; set; }
            public string ParamsLabel { get; set; }
            public int ParamsUseType { get; set; }
            public int ParamsSourceType { get; set; }
        }
    }
}