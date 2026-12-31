using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.TuanMarket
{
    public class GetConsumeCardListResponse : ResponseModel<List<GetConsumeCardListModel>> { }

    public class GetConsumeCardListModel
    {
        /// <summary>
        /// 促销活动类型【1、活动；2、优惠；3、团购】
        /// </summary>
        public int ActType { get; set; } = 3;
        /// <summary>
        /// 分类名称
        /// </summary>
        public string PromotionGroup { get; set; }
        /// <summary>
        /// 促销活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 状态【1、未开始；2、进行中】
        /// </summary>
        public int ActStatus { get; set; }
        /// <summary>
        /// 团购类型【1、团购；2、拼团；3、秒杀】")
        /// </summary>
        public int TuanType { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 支付类型【0、免费；1、积分；2、金额；3、混合】
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 划线价【市场价】
        /// </summary>
        public double ScribePrice { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 详情地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 活动简介
        /// </summary>
        public string Article { get; set; }
        /// <summary>
        /// 活动规则
        /// </summary>
        public string Pact { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 小图
        /// </summary>
        public string PhotoForList { get; set; }
        /// <summary>
        /// 范围类型【1、全场通用；2、适合商户】
        /// </summary>
        public int ScopeType { get; set; }
        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
