package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员积分变动日统计
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class MemberBonusChangeDaily extends BaseBiEntity {

    /**
     * 会员增加积分数
     */
    @Field("AddBonus")
    private Long addBonus;

    /**
     * 会员使用积分数
     */
    @Field("UseBonus")
    private Long useBonus;
}
