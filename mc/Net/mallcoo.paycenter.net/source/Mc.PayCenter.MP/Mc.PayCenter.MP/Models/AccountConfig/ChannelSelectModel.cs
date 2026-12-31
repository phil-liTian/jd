using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class ChannelSelectModel
    {
        public List<ChannelSelect> WechatChannels { get; set; }
        public List<ChannelSelect> WebChannels { get; set; }
        public List<ChannelSelect> AppChannels { get; set; }
        public List<ChannelSelect> AliChannels { get; set; }

        public ChannelSelectModel()
        {
            WechatChannels=new List<ChannelSelect>();
            WebChannels = new List<ChannelSelect>();
            AppChannels = new List<ChannelSelect>();
            AliChannels = new List<ChannelSelect>();
        }
    }

    public class ChannelSelect
    {
        public ChannelExtend Extend { get; set; }
        public bool Selected { get; set; }
    }
}