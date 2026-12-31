package com.jd.mallcoo.open.api.web.model.coupon.model;

import com.jd.mallcoo.open.api.web.model.coupon.entity.DailyPartTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;

/**
 * 券核销检查接口返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckByVCodeModel {

    /**
     * 券ID
     */
    private Long couponID;

    /**
     * 券标题(名称)
     */
    private String couponName;

    /**
     * 卡券规则编号
     */
    private String couponRuleNo;

    /**
     * 券副标题
     */
    private String couponSubtitle;

    /**
     * 卡券类型
     */
    private Integer couponType;

    /**
     * 券简介
     */
    private String couponDesc;

    /**
     * 启用时间
     */
    private Date enableTime;

    /**
     * 过期时间
     */
    private Date overdueTime;

    /**
     * 每周可用时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    private List<Integer> partTimeList = new ArrayList<>();

    /**
     * 每日可用时段
     */
    private List<DailyPartTime> dptList = new ArrayList<>();

    /**
     * 单张成本[元]
     */
    private Double singleCosts;

    /**
     * 单张补贴
     */
    private Double subsidy;

    /**
     * 减免金额【代金券专用】
     */
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用)[元]【代金券专用】
     */
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    private Double discountAmount;

    /**
     * 抵用金额(元)【停车券专用】
     */
    private Double insteadMoney;

    /**
     * 抵消时常(分钟)【停车券专用】
     */
    private Long insteadTime;

    /**
     * 兑换说明【兑换券专用】
     */
    private String exchangeInfo;

    /**
     * 优惠说明【优惠券专用】
     */
    private String promotionInfo;

    /**
     * 使用状态 1：已使用 2：未使用
     */
    private Integer useState;

    /**
     * 使用时间（兼容旧字段）
     */
    @Deprecated
    private Date useTiem;

    /**
     * 使用时间
     */
    private Date useTime;

    /**
     * 券所属的用户手机号
     */
    private String mobile;
}
