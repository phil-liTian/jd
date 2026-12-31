using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class GetSeckillReponse
    {

        public SeckillBModel seckill { get; set; }

        public List<SeckillItemModel> seckillItems { get; set; }
    }

    public class SeckillBModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public SeckillType ActivityType { get; set; }

        /// <summary>
        /// 活动日期
        /// </summary>
        public DateTime ActivityDate { get; set; }

        /// <summary>
        /// 活动时段
        /// </summary>
        public SeckillPeriod Period { get; set; }

        /// <summary>
        /// 活动开始时间(等于活动日期加活动时段开始时间，冗余字段方便查询)
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间(=活动日期加活动时段结束时间，冗余字段方便查询)
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 可用时段 1 周一 2 周二 3 周三 以此类推
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTimeItem> DPTList { get; set; }


        /// <summary>
        /// 库存释放类型 0 不处理  1 到期自动释放库存   
        /// </summary>
        public int StockReleaseType { get; set; }
    }
}
