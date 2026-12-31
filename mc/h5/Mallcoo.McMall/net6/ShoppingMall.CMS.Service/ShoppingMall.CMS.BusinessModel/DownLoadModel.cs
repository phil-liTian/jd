using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DownLoadReqeust
    {
        public long GroupID { get; set; }
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public DateTime? CreateTimeBegin { get; set; }

        public DateTime? CreateTimeEnd { get; set; }

        public DownLoadStatus? DownLoadStatus { get; set; }

        public DownLoadType? DownLoadType { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public DownLoadReqeust()
        {
            this.PageSize = 10;
        }
    }

    public class DownLoadDomin
    {
        public long Count { get; set; }

        public List<DownLoadItem> DownLoads { get; set; }

        public DownLoadDomin()
        {
            this.DownLoads = new List<DownLoadItem>();
        }
    }

    public class DownLoadItem
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 后台用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 后台用户ID
        /// </summary>
        public string UName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 导出任务类型
        /// </summary>
        public DownLoadType DownLoadType { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        public string FilterExp { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public DownLoadStatus DownLoadStatus { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开始导出时间
        /// </summary>
        public DateTime ExportInTime { get; set; }

        /// <summary>
        /// 开始导出时间
        /// </summary>
        public DateTime ExportEndTime { get; set; }

        public string GetCostTime()
        {
            TimeSpan ts1 = new TimeSpan(ExportInTime.Ticks);
            TimeSpan ts2 = new TimeSpan(ExportEndTime.Ticks);
            TimeSpan ts3 = ts1.Subtract(ts2).Duration();
            //你想转的格式
            return ts3.TotalSeconds.ToString();
        }
    }


}
