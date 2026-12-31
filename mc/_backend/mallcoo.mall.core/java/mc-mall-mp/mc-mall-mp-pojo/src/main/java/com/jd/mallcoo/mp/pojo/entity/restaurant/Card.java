package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员等级限制
 */
@Data
public class Card {

    /**
     * 卡ID
     */
    @Field("ID")
    private String id;

    /**
     * 卡名称
     */
    @Field("Name")
    private String name;
}
