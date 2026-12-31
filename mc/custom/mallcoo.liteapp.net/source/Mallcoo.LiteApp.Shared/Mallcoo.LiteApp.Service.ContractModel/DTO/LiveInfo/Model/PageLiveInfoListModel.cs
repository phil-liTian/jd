using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class PageLiveInfoListModel
    {
        /// <summary>
        /// data
        /// </summary>
        public List<PageLiveInfoListModelEntity> Data { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount { get; set; }
    }

    public class PageLiveInfoListModelEntity
    {
        public long RoomId { get; set; }
        public string RoomName { get; set; }
        public string CoverImg { get; set; }
        public int LiveSatus { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<Good> Goods { get; set; }
        public List<LiveReplay> LiveReplay { get; set; }
    }

    public class Good
    {
        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImg { get; set; }

        public string Url { get; set; }

        public string Name { get; set; }

        public float Price { get; set; }

    }

    public class LiveReplay
    {
        public DateTime ExpireTime { get; set; }
        public DateTime CreateTime { get; set; }
        public string MediaUrl { get; set; }
    }

}
