using Mc.Tuan.Enum;

namespace Mc.Tuan.MP.ContracModel
{
    /// <summary>
    /// 团购营销活动返回参数
    /// </summary>
    public class TuanActivityModel
    {
        /// <summary>
        /// 营销活动ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 活动分类
        /// </summary>
        public TuanActivityType Type { get; set; }
        /// <summary>
        /// 团购活动分类描述
        /// </summary>
        public string TypeDesc { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 参加活动商品数量
        /// </summary>
        public int GoodsNumber { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public TuanActivityStatus Status { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDesc { get; set; }
    }
}
