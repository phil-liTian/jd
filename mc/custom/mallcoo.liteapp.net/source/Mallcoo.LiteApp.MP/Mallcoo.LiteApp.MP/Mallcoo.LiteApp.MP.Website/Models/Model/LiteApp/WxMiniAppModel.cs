using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.MiniApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class WxMiniAppModel : WxMiniApp
    {
        public bool IsStandardTemplate { get; set; }
        public List<PluginListModel> PluginList { get; set; }
    }

    public class AliMiniAppModel : AliMiniApp
    {
        public bool IsStandardTemplate { get; set; }
        public List<PluginListModel> PluginList { get; set; }
    }

    public class YunshanfuMiniAppModel : YunshanfuMiniApp
    {
        public bool IsStandardTemplate { get; set; }
        public List<PluginListModel> PluginList { get; set; }
    }
}