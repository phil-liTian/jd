package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员积分使用日统计
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class MemberBonusUseDaily extends BaseBiEntity {

    /**
     * 积分兑换使用积分数
     */
    @Field("GiftBonus")
    private Long giftBonus;

    /**
     * 线上礼品兑换笔数
     */
    @Field("GiftNumber")
    private Long giftNumber;
}
