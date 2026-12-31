package com.jd.mallcoo.mp.pojo.entity.promotion;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 会员优惠
 */
@Data
public class MemberBenefit {

    /**
     * 会员类型编号
     */
    @Field("MallCardTypeID")
    private Long mallCardTypeID;

    /**
     * 会员类型名称
     */
    @Field("MallCardTypeName")
    private String mallCardTypeName;

    /**
     * 优惠金额
     */
    @Field("BenefitAmount")
    private BigDecimal benefitAmount;

    /**
     * 优惠积分
     */
    @Field("BenefitBonus")
    private BigDecimal benefitBonus;

    /**
     * 是否付费会员
     */
    @Field("IsSVip")
    private Boolean isSVip;
}
