package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-04-06
 */
public class MallCardPreDeConditionModel {

    public long UserID;

    //
    // 摘要:
    //     会员卡号
    public String CardNo;

    //
    // 摘要:
    //     手机号（Mobile）
    public String Mobile;

    //
    // 摘要:
    //     计算开始时间（StartTime）
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime StartTime;

    //
    // 摘要:
    //     计算结束时间（EndTime）
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime EndTime;

    //
    // 摘要:
    //     计算执行时间（RunTime）
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime RunTime;

    //
    // 摘要:
    //     调整前等级（CardTypeBeforeID）
    public long CardTypeBeforeID;

    //
    // 摘要:
    //     调整前等级名称（TitleBefore）
    public String TitleBefore;

    //
    // 摘要:
    //     需要调整的目标等级（CardTypeAfterID）
    public long CardTypeAfterID;

    //
    // 摘要:
    //     需要调整的目标等级名称（TitleAfter）
    public String TitleAfter;

    //
    // 摘要:
    //     是否降级（IsDe）
    public Boolean IsDe;

    //
    // 摘要:
    //     降级预计算周期详情
    public List<MallCardPreDeDetailModel> MallCardPreDeDetailList;

    //
    // 摘要:
    //     降级描述（Remark）
    public String Remark;

    //
    // 摘要:
    //     降级规则ID
    public long GradeChangeRuleID;

    //
    // 摘要:
    //     规则升降级数值
    public double ConditionValue;

    //
    // 摘要:
    //     MallCard升降级数值
    public double MallCardConditionValue;

    //
    // 摘要:
    //     降级条件:1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于
    public Integer DeGradeCondition;

    //
    // 摘要:
    //     保级进度
    public String GradingPlannedSpeed;

    public static  class  MallCardPreDeDetailModel{
        //
        // 摘要:
        //     降级规则ID
        public long GradeChangeRuleID ;

        //
        // 摘要:
        //     升降级数值
        public double ConditionValue ;

        //
        // 摘要:
        //     MallCard升降级数值
        public double MallCardConditionValue ;

        //
        // 摘要:
        //     降级时间条件：1:最近一年, 2:本财年, 3:变为当前等级之日起n年内或者n月内
        public Integer DeGradeTimeCondition ;

        //
        // 摘要:
        //     降级条件：1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于,
        public Integer DeGradeCondition ;

        //
        // 摘要:
        //     升降级时间年条件（变为当前等级之日起n年内）:1代表一年, 2代表二年, 3代表三年, 4代表四年, 5代表五年, 63代表3个月内, 66代表6个月内,
        //     69代表9个月内,
        public Integer GradeTimeYearCondition ;

        //
        // 摘要:
        //     计算开始时间（StartTime）
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        public LocalDateTime StartTime ;

        //
        // 摘要:
        //     计算结束时间（EndTime）
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        public LocalDateTime EndTime ;

        //
        // 摘要:
        //     计算执行时间（RunTime）
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        public LocalDateTime RunTime ;

        //
        // 摘要:
        //     是否降级（IsDe）：true为降级，false：保级
        public Boolean IsDe ;

        //
        // 摘要:
        //     调整前等级（CardTypeBeforeID）
        public long CardTypeBeforeID ;

        //
        // 摘要:
        //     调整前等级名称（TitleBefore）
        public String TitleBefore ;

        //
        // 摘要:
        //     需要调整的目标等级（CardTypeAfterID）
        public long CardTypeAfterID ;

        //
        // 摘要:
        //     需要调整的目标等级名称（TitleAfter）
        public String TitleAfter ;

        //
        // 摘要:
        //     降级描述（Remark）
        public String Remark ;

        //
        // 摘要:
        //     保级进度
        public String GradingPlannedSpeed ;

        //
        // 摘要:
        //     自定义-年月日，数值
        public int CustomNumber ;
    }
}
