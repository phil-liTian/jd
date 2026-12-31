using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序版本列表查询
    /// </summary>
    public class MiniVersionListQueryResponse : BaseAlipayMiniResponse
    {
        public List<AppVersionInfo> app_version_infos;
    }
    
    public class AppVersionInfo
    {
        public string bundle_id { get; set; }
        public string app_version { get; set; }
        public string version_description { get; set; }
        public string version_status { get; set; }
        public string create_time { get; set; }
    }
}
