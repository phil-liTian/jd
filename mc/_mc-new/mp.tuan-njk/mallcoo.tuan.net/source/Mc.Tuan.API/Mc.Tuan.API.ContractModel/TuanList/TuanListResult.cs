using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel.TuanList
{
    public class TuanResultModel
    {
        /// <summary>
        /// 团购ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public TuanType Type { get; set; }
        /// <summary>
        /// 分类Id
        /// </summary>
        public long CategoryId { get; set; }

        #region 价格
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 团购价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }
        /// <summary>
        /// 拼主价
        /// </summary>
        public decimal GroupMasterPrice { get; set; }
        #endregion
        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// 有效开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }
        /// <summary>
        /// 有效结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        
        /// <summary>
        /// 展示开始时间
        /// </summary>
        public DateTime ShowBeginTime { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        public DateTime ShowEndTime { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Weight { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 上下架状态[1|上架，0|下架]
        /// </summary>
        public ShelfStatusType ShelfStatus { get; set; }

        /// <summary>
        /// 大图
        /// </summary>
        public string BigImage { get; set; }

        /// <summary>
        /// 小图
        /// </summary>
        public string SmallImage { get; set; }
     
        /// <summary>
        /// 是否在列表展示
        /// </summary>
        public bool Showable { get; set; }
        /// <summary>
        /// 是否支持退款
        /// </summary>
        public bool Refundable { get; set; }
        /// <summary>
        /// 已购买人数
        /// </summary>
        public int Saled { get; set; }
        /// <summary>
        /// 限购
        /// </summary>
        public int BuyLimit { get; set; }
        /// <summary>
        /// 起购数量
        /// </summary>
        public int BuyMinLimit { get; set; }
        /// <summary>
        /// 需要会员卡才可购买
        /// </summary>
        public bool NeedMallCard { get; set; }
        /// <summary>
        /// 团购详情
        /// </summary>
        public string TuanDetail { get; set; }
        /// <summary>
        /// 团购须知
        /// </summary>
        public string TuanReadme { get; set; }
        /// <summary>
        /// 团购购买等级
        /// </summary>
        public long[] MallCardIDs { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime;

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreateID;

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator;

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime;

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdateID;

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator;
        /// <summary>
        /// 团购URL
        /// </summary>
        public string TuanUrl { get; set; }

        /// <summary>
        /// 是否支持动态抵扣积分
        /// </summary>
        public bool IsAllowDynamicDeduct { get; set; }
        /// <summary>
        /// 是否支持积分抵扣
        /// </summary>
        public bool IsAllowScoreDeduct { get; set; }

        #region 旧版积分抵扣
        /// <summary>
        /// 最多使用积分
        /// </summary>
        public long MaxDeductScore { get; set; }

        /// <summary>
        /// 最小抵现积分
        /// </summary>
        public long MinDeductScore { get; set; }
        #endregion

        #region 全积分支付新增字段

        /// <summary>
        /// 团购价需支付金额
        /// </summary>
        public decimal TuanPayAmount { get; set; }
        /// <summary>
        /// 拼团价需支付金额
        /// </summary>
        public decimal GroupPayAmount { get; set; }
        /// <summary>
        /// 团购价需支付积分
        /// </summary>
        public long TuanPayScore { get; set; }
        /// <summary>
        /// 拼团价需支付积分
        /// </summary>
        public long GroupPayScore { get; set; }
        /// <summary>
        /// 拼主价需支付金额
        /// </summary>
        public decimal GroupMasterPayAmount { get; set; }
        /// <summary>
        /// 拼主价需支付积分
        /// </summary>
        public long GroupMasterPayScore { get; set; }
        /// <summary>
        /// 是否兼容全积分支付，用于兼容老版本积分支付
        /// </summary>
        public bool IsCompatFullScore { get; set; }

        #endregion
    }

    public class TuanListResultModel
    {
        /// <summary>
        /// 团购列表
        /// </summary>
        public List<TuanResultModel> Tuans { get; set; }

        /// <summary>
        /// 记录条数
        /// </summary>
        public long Count { get; set; }
    }

    /// <summary>
    /// 团购列表查询结果
    /// </summary>
    public class TuanListResult: ResponseModel<TuanListResultModel>
    {

    }




    /// <summary>
    /// 团购详情
    /// </summary>
    public class TuanResultDto : ResponseModel<TuanResultModel>
    {
    }
}
