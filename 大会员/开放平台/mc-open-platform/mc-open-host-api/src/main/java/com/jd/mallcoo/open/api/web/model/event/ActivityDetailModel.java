package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 活动详情模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ActivityDetailModel {
    /**
     * 活动ID
     */
    private Long activityID;

    /**
     * 活动名称
     */
    private String name;

    /**
     * 副标题
     */
    private String subTitle;

    /**
     * 活动图片
     */
    private String photo;

    /**
     * 活动内容
     */
    private String article;

    /**
     * 协议/条款
     */
    private String pact;

    /**
     * 开始时间
     */
    private Date startTime;

    /**
     * 结束时间
     */
    private Date endTime;

    /**
     * 排序
     */
    private Integer rank;

    /**
     * 活动分类ID
     */
    private Long activityCategoryID;

    /**
     * 活动子分类ID
     */
    private Long activitySubCategoryID;

    /**
     * 是否需要报名
     */
    private Boolean isNeedSign;

    /**
     * 是否需要审核
     */
    private Boolean isAudit;

    /**
     * 报名开始时间
     */
    private Date signStartTime;

    /**
     * 报名结束时间
     */
    private Date signEndTime;

    /**
     * 是否抵扣积分
     */
    private Boolean isDeductionBonus;

    /**
     * 抵扣积分数
     */
    private Integer deductionBonus;

    /**
     * 总数量限制
     */
    private Integer totalCountLimit;

    /**
     * 是否需要绑定手机号
     */
    private Boolean isBindMobile;

    /**
     * 是否需要会员卡类型
     */
    private Boolean isNeedCardType;

    /**
     * 是否所有会员卡类型
     */
    private Boolean isAllCardType;

    /**
     * 会员卡类型名称
     */
    private String mallCardTypeName;

    /**
     * 小程序页面URL
     */
    private String miniPageUrl;

    /**
     * 页面URL
     */
    private String pageUrl;
}
