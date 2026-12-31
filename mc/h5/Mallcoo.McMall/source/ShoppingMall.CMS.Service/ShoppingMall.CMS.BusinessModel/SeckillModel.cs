using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class SeckillItemModel
    {
        #region 商品
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品Code
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品Name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片原始url
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 商品图片完整url
        /// </summary>
        public string PhotoFullUrl { get; set; }
        #endregion

        public string ShopName { get; set; }

        #region 规格
        /// <summary>
        /// 规格销售价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SpecID { get; set; }

        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 规格库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 秒杀库存
        /// </summary>
        public long SeckillStock { get; set; }

 
        #endregion

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 秒杀价
        /// </summary>
        public decimal SeckillPrice { get; set; }

        /// <summary>
        /// 秒杀需支付价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 秒杀需支付积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 秒杀活动子集Id 单个活动内id唯一
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 商户的状态
        /// </summary>
        public Status ShopStatus { get; set; }
    }

    /// <summary>
    /// 秒杀model（含统计秒杀金额和订单数）
    /// </summary>
    public class SeckillModel
    {
        /// <summary>
        /// 编号
        /// </summary>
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
        /// 审核状态（仅商户）
        /// </summary>
        public AuditStatusEnum AuditStatus { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion


        #region 统计字段

        /// <summary>
        /// 订单实付秒杀金额
        /// </summary>
        public decimal TotalSeckillPrice { get; set; }
        /// <summary>
        /// 秒杀成功付款订单数
        /// </summary>
        public int PayedOrderCount { get; set; }

        #endregion
    }

    public class SeckillsRequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        public string Name { get; set; }
        public DateTime? ActivityDate { get; set; }

        /// <summary>
        /// 活动分类
        /// </summary>
        public SeckillClassify Classify { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public SeckillType ActivityType { get; set; }

        /// <summary>
        /// 0 全部 1 已上线 2 待审核 3 已下线
        /// </summary>
        public int ActStatus { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public SeckillsRequestModel()
        {
            PageIndex = 1;
            PageSize = 10;
            ActivityType = SeckillType.TimePeriod;
        }
    }

    public class SeckillGetDetailRequest
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }
        public long ID { get; set; }
    }

    public class SeckillOnlineRequest
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }
        public long ID { get; set; }
    }

    public class SeckillOfflineRequest
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }
        public long ID { get; set; }
    }

    public class SeckillDeleteRequest
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
        public long ID { get; set; }
    }

    public class SeckillChangeRankRequest
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }
        public long ID { get; set; }
        public int Rank { get; set; }
    }

    public class ExistSamePeriodRequest
    {
        /// <summary>
        /// 检查时排除指定秒杀id
        /// </summary>
        public long ID { get; set; }
        public long MallID { get; set; }

        public SeckillType ActivityType { get; set; }
        public DateTime ActivityDate { get; set; }
        public SeckillPeriod Period { get; set; }

        public DateTime BeginTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<long> SpecIDs { get; set; }
    }

    public class GetSettingRequest
    {
        public long MallID { get; set; }
    }
}
