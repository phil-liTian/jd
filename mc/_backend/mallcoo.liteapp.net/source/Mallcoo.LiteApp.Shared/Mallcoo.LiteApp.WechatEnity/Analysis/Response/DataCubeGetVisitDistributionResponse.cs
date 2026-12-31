using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class DataCubeGetVisitPageResponse : BaseResponse
    {
        public string ref_date { get; set; }

        public List<GetVisitPageDataItem> list { get; set; }
    }

    public class GetVisitPageDataItem
    {
        /// <summary>
        /// 页面路径
        /// </summary>
        public string page_path { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public long page_visit_pv { get; set; }

        /// <summary>
        /// 访问人数
        /// </summary>
        public long page_visit_uv { get; set; }

        /// <summary>
        /// 次均停留时长
        /// </summary>
        public float page_staytime_pv { get; set; }

        /// <summary>
        /// 进入页次数
        /// </summary>
        public long entrypage_pv { get; set; }

        /// <summary>
        /// 退出页次数
        /// </summary>
        public long exitpage_pv { get; set; }

        /// <summary>
        /// 转发次数
        /// </summary>
        public long page_share_pv { get; set; }

        /// <summary>
        /// 转发人数
        /// </summary>
        public long page_share_uv { get; set; }
    }
}
