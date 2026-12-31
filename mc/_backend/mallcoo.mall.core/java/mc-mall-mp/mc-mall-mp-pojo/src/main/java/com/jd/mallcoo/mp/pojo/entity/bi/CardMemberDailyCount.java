package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员日统计
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CardMemberDailyCount extends BaseBiEntity {

    /**
     * 新增会员数
     */
    @Field("Count")
    private Integer count;
}
