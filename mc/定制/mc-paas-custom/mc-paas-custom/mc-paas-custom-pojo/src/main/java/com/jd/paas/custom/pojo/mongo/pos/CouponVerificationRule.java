package com.jd.paas.custom.pojo.mongo.pos;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 16:33
 * @Desc 券核销规则管理
 */
@Document(collection = "CouponVerificationRule")
@Data
public class CouponVerificationRule extends BaseEntity {

    /**
     * 项目ID
     */
    private Long mallId;

    /**
     * 券模板ID
     */
    private Long couponTemplateId;

    /**
     * 券模板编号
     */
    private String couponTemplateCode;

    /**
     * 券标题
     */
    private String couponTitle;

    /**
     * 规则类型
     * 1可叠加券，2不可叠加券
     */
    private int ruleType;

    /**
     * 抵扣条件
     * 例如：满多少元可用
     */
    private Double deductionCondition;

    /**
     * 抵扣金额
     */
    private double deductionAmount;

    /**
     * 单笔最多可用张数
     */
    private Integer maxUsagePerOrder;

    /**
     * 生效时间-开始
     */
    private LocalDateTime effectiveTimeStart;

    /**
     * 生效时间-结束
     */
    private LocalDateTime effectiveTimeEnd;

    /**
     * 规则状态
     * 0待生效、1生效中、2已下架
     */
    private int ruleStatus;
}
