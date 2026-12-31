using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地团购配置
    /// </summary>
    public class XTDGrouponConfig : LBaseMPEntity
    {
        /// <summary>
        /// 配置名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 团购展示方式
        /// </summary>
        public CommonTuanShowType CommonTuanShowType { get; set; }
        /// <summary>
        /// 拼团展示方式
        /// </summary>
        public GroupTuanShowType GroupTuanShowType { get; set; }
        /// <summary>
        /// 秒杀
        /// </summary>
        public FlashSale FlashSale { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public PublishStatus Status { get; set; }
        /// <summary>
        /// 是否开启每日秒杀
        /// </summary>
        public bool IsOpenDaySeckill { get; set; } = true;
    }
    /// <summary>
    /// 秒杀
    /// </summary>
    public class FlashSale
    {
        /// <summary>
        ///团购的id
        /// </summary>
        public List<long> TuanIDs { get; set; }
        /// <summary>
        /// 秒杀展示方式
        /// </summary>
        public FlashTuanShowType FlashTuanShowType { get; set; }
    }
}
