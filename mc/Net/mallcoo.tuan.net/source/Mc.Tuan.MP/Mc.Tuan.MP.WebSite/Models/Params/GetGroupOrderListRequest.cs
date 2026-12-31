using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Models
{
    public class GetGroupOrderListRequest
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 成团开始时间
        /// </summary>
        public string BeginTime { get; set; }

        /// <summary>
        /// 成团结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 开团开始时间
        /// </summary>
        public string OpenBeginTime { get; set; }
        /// <summary>
        /// 开团结束时间
        /// </summary>
        public string OpenEndTime { get; set; }
        /// <summary>
        /// 拼单编号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 拼主价类型
        /// </summary>
        public string MasterPriceType { get; set; }
        /// <summary>
        /// 成团方式
        /// </summary>
        public string FoundGroupWay { get; set; }
        /// <summary>
        /// 拼团状态
        /// </summary>
        public string GroupStatus { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        public GetGroupOrderListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}