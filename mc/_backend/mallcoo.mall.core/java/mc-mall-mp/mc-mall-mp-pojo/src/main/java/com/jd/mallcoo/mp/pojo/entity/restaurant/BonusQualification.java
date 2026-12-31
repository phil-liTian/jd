package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 积分资格
 */
@Data
public class BonusQualification {

    /**
     * 是否扣减积分
     */
    @Field("IsNeedBonus")
    private Boolean isNeedBonus;

    /**
     * 需要的积分
     */
    @Field("Bonus")
    private BigDecimal bonus;

    /**
     * 是否退还积分如果提前取消
     */
    @Field("IsRevertBonusIfCancel")
    private Boolean isRevertBonusIfCancel;
}
