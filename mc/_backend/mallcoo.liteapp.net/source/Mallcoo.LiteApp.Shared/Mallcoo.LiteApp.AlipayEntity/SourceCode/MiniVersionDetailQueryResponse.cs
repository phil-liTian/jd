using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序版本详情查询
    /// </summary>
    public class MiniVersionDetailQueryResponse : BaseAlipayMiniResponse
    {
        public string app_version { get; set; }
        public string app_name { get; set; }
        public string app_english_name { get; set; }
        public string app_logo { get; set; }
        public string version_desc { get; set; }
        /// <summary>
        /// INIT-开发中，AUDITING-审核中，WAIT_RELEASE-审核通过，AUDIT_REJECT-审核驳回，RELEASE-已上架，GRAY-灰度中，OFFLINE-下架
        /// </summary>
        public string status { get; set; }
        public string reject_reason { get; set; }
        public string scan_result { get; set; }
        public string gmt_create { get; set; }
        public string gmt_apply_audit { get; set; }
        public string gmt_online { get; set; }
        public string gmt_offline { get; set; }
        public string app_desc { get; set; }
        public string gmt_audit_end { get; set; }
        public string service_region_type { get; set; }
        public string service_phone { get; set; }
        public string service_email { get; set; }
        public PackageInfoList package_info_list { get; set; }
    }

    public class PackageInfoList 
    {
        public string package_name { get; set; }
        public string package_desc { get; set; }
        public string doc_url { get; set; }
        public string status { get; set; }
        public string package_open_type { get; set; }
    }
}
