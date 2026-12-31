package com.jd.mallcoo.custom.mpcore.client.hui.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class PromotionDetailResponse {
    public long ID;

    /// <summary>
    /// 名称
    /// </summary>
    public String Name;

    /// <summary>
    /// 副标题
    /// </summary>
    public String SubTitle;

    /// <summary>
    /// 一级分类ID
    /// </summary>
    public Long CategoryID;

    /// <summary>
    /// 二级分类ID
    /// </summary>
    public Long SubCategoryID;

    /// <summary>
    /// 规则
    /// </summary>
    public String Pact;

    /// <summary>
    ///活动开始时间
    /// </summary>
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime StartTime;

    /// <summary>
    ///活动结束时间
    /// </summary>
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime EndTime;

    /// <summary>
    ///展示开始时间
    /// </summary>
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime ShowStartTime;

    /// <summary>
    ///展示结束时
    /// </summary>
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime ShowEndTime;

    /// <summary>
    /// 排序权重
    /// </summary>
    public int Rank;

    /// <summary>
    /// 头图
    /// </summary>
    public String Photo;
    /// <summary>
    /// 图片用于列表(小图)
    /// </summary>
    public String PhotoForList;

    /// <summary>
    /// 活动详情（富文本框）
    /// </summary>
    public String Article;
    /// <summary>
    /// 活动状态 1|进行中，2|即将开始，3|已结束
    /// </summary>
    public int State;

    /**
     * 活动用途
     * 1：活动
     * 2：优惠
     * 3：活动拷贝(作废)
     */
    public Integer UsedForType;

    /// <summary>
    /// 是否需要报名
    /// </summary>
    public Boolean IsNeedSign;

    /// <summary>
    ///报名开始时间
    /// </summary>
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime SignStartTime;

    /// <summary>
    ///报名结束时间
    /// </summary>
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime SignEndTime;

    /// <summary>
    /// 是否需要审核
    /// </summary>
    public Boolean IsAudit;

    /// <summary>
    /// 是否需要绑定手机号
    /// </summary>
    public Boolean IsBindMobile;

    /// <summary>
    /// 是否需要扣减积分
    /// </summary>
    public Boolean IsDeductionBonus;

    /// <summary>
    /// 扣减的积分值，与IsDeductionBonus组合使用（正数）
    /// </summary>
    public double DeductionBonus;

    /// <summary>
    /// 是否限制会员等级
    /// </summary>
    public Boolean IsNeedCardType;

    /// <summary>
    /// 是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
    /// </summary>
    public Boolean IsAllCardType;

    /// <summary>
    ///参与商场会员卡类型ID
    /// </summary>
    public List<Long> MallCardTypeIDList;

    /// <summary>
    ///参与商场会员卡类型名称,逗号分隔
    /// </summary>
    public String MallCardTypeName;

    /// <summary>
    ///总人数限制
    /// </summary>
    public Integer TotalCountLimit;

    /// <summary>
    /// 奖励计划集合
    /// </summary>
    public List<RewardPlan> RewardPlanList;

    /// <summary>
    /// 活动创建时间
    /// </summary>
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime CreateTime;

    public static class RewardPlan {
        /// <summary>
        ///自增主键
        /// </summary>
        public Long ID;
        /// <summary>
        /// 起始日期
        /// </summary>
        public Integer StartDay;
        /// <summary>
        /// 截止日期
        /// </summary>

        public Integer EndDay;
        ;
        /// <summary>
        /// 券ID
        /// </summary>
        public Long CardVoucherID;
        /// <summary>
        /// 卡券类型ID
        /// </summary>
        public Integer CardVoucherTypeID;
        /// <summary>
        /// 投放量
        /// </summary>
        public Long UseNumber;
        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        public Boolean IsEDMaxGetInfinite;
        /// <summary>
        /// 每日上限
        /// </summary>
        public Long PerDayLimite;
        /// <summary>
        /// 每日剩余上限
        /// </summary>
        public Long BalancePerDayLimite;
        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        public Boolean IsEPMaxGetInfinite;
        /// <summary>
        /// 每人至多领取
        /// </summary>
        public Long PerLimit;
        ;;
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        public Double Points;
        /// <summary>
        /// 每位用户领取限制
        /// </summary>
        public Long GetLimit;
        ;
        /**
         * 奖励类型
         * 1:积分奖励
         * 2:券奖励
         * 3:抽奖奖励
         */
        public Integer RewardType;
        /// <summary>
        /// 卡券系统投放量ID
        /// </summary>
        public long RefID;
    }

}
