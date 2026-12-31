package com.jd.mallcoo.custom.core.client.promotion.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDateTime;
import java.util.List;

public class ActivityBatchModel {

    //
    // 摘要:
    //     总人数限制
    public Integer TotalCountLimit;
    //
    // 摘要:
    //     参与商场会员卡类型名称,逗号分隔
    public String MallCardTypeName;
    //
    // 摘要:
    //     参与商场会员卡类型ID
    public List<Long> MallCardTypeIDList;
    //
    // 摘要:
    //     是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
    public boolean IsAllCardType;
    //
    // 摘要:
    //     是否限制会员等级
    public boolean IsNeedCardType;
    //
    // 摘要:
    //     扣减的积分值，与IsDeductionBonus组合使用（正数）
    public double DeductionBonus;
    //
    // 摘要:
    //     是否需要扣减积分
    public boolean IsDeductionBonus;
    //
    // 摘要:
    //     是否需要绑定手机号
    public boolean IsBindMobile;
    //
    // 摘要:
    //     是否需要审核
    public boolean IsAudit;
    //
    // 摘要:
    //     报名结束时间
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
//    public LocalDateTime SignEndTime;
    public String SignEndTime ;
    public LocalDateTime getSignEndTime() {
        if(StringUtils.isNotEmpty(SignEndTime)){
            return DateTimeUtil.getLocalDateTimeFromStr(SignEndTime.replaceAll("T", " ").replaceAll("/","-"), "");
        }
        return null;
    }
    //
    // 摘要:
    //     报名开始时间
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
//    public LocalDateTime SignStartTime;
    public String SignStartTime ;
    public LocalDateTime getSignStartTime() {
        if(StringUtils.isNotEmpty(SignStartTime)){
            return DateTimeUtil.getLocalDateTimeFromStr(SignStartTime.replaceAll("T", " ").replaceAll("/","-"), "");
        }
        return null;
    }
    //
    // 摘要:
    //     是否需要报名
    public boolean IsNeedSign;
//    public PromotionUsedForType UsedForType;
    //
    // 摘要:
    //     活动状态 1|进行中，2|即将开始，3|已结束
    public int State;
    //
    // 摘要:
    //     活动详情（富文本框）
    public String Article;
    //
    // 摘要:
    //     图片用于列表(中图)
    public String MidPhotoForList;
    //
    // 摘要:
    //     图片用于列表(小图)
    public String PhotoForList;
    //
    // 摘要:
    //     头图
    public String Photo;
    //
    // 摘要:
    //     排序权重
    public int Rank;
    //
    // 摘要:
    //     活动结束时间
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
//    public LocalDateTime EndTime;
    public String EndTime ;
    public LocalDateTime getEndTime() {
        if(StringUtils.isNotEmpty(EndTime)){
            return DateTimeUtil.getLocalDateTimeFromStr(EndTime.replaceAll("T", " ").replaceAll("/","-"), "");
        }
        return null;
    }
    //
    // 摘要:
    //     活动开始时间
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
//    public LocalDateTime StartTime;
    public String StartTime ;
    public LocalDateTime getStartTime() {
        if(StringUtils.isNotEmpty(StartTime)){
            return DateTimeUtil.getLocalDateTimeFromStr(StartTime.replaceAll("T", " ").replaceAll("/","-"), "");
        }
        return null;
    }
    //
    // 摘要:
    //     规则
    public String Pact;
    //
    // 摘要:
    //     二级分类ID
    public Long SubCategoryID;
    //
    // 摘要:
    //     一级分类ID
    public Long CategoryID;
    //
    // 摘要:
    //     副标题
    public String SubTitle;
    //
    // 摘要:
    //     名称
    public String Name;
    public long ID;
    //
    // 摘要:
    //     奖励计划集合
//    public List<ActivityRewardPlan> RewardPlanList;
    //
    // 摘要:
    //     活动创建时间
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
//    public LocalDateTime CreateTime;
    public String CreateTime ;
    public LocalDateTime getCreateTime() {
        if(StringUtils.isNotEmpty(CreateTime)){
            return DateTimeUtil.getLocalDateTimeFromStr(CreateTime.replaceAll("T", " ").replaceAll("/","-"), "");
        }
        return null;
    }

}
